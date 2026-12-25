using System.Collections.Concurrent;
using chatyRealtime.Application.Dtos;
using chatyRealtime.Application.GlobalExceptions;
using chatyRealtime.Domain.Entities;
using chatyRealtime.Infrastructure.Identity;
using chatyRealtime.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace chatyRealtime.Infrastructure.Services.Chat.Services;

[Authorize]
public class ChatHubService(UserManager<AppUser> userManager, ChatyDbContext chatyDbContext, ILogger<ChatHubService> logger) : Hub
{
    private static readonly object PresenceLock = new();
    private static readonly Dictionary<string, HashSet<string>> OnlineUsers = new();

    private static readonly ConcurrentDictionary<string, Queue<DateTime>> MessageAttempts = new();
    private const int MessageLimit = 8;
    private static readonly TimeSpan MessageWindow = TimeSpan.FromSeconds(60);
    private static bool CanSendMessage(string userId)
    {
        var attempts = MessageAttempts.GetOrAdd(userId, _ => new Queue<DateTime>());
        lock (attempts)
        {
            var now = DateTime.UtcNow;
            while (attempts.Count > 0 && now - attempts.Peek() >= MessageWindow)
            {
                attempts.Dequeue();
            }
            if (attempts.Count >= MessageLimit) return false;
            attempts.Enqueue(now);
            return true;
        }
    }

    private async Task<Response<T>> ExecuteSafely<T>(Func<Task<T>> action)
    {
        try
        {
            var result = await action();
            return Response<T>.Success(result, "");
        }catch(ChatException ex)
        {
            return Response<T>.Failure(ex.Code, ex.Message);
        }catch(Exception ex)
        {
            logger.LogError(ex, "Unexpected error in ChatHub.");
            return Response<T>.Failure("INTERNAL_ERROR", "An unexpected error occurred. Please try again later.");
        }
    }
    private void AddConnection(string userId, string connectionId, out bool isFirstConnection)
    {
        lock (PresenceLock)
        {
            if (!OnlineUsers.TryGetValue(userId, out var connections))
            {
                connections = [];
                OnlineUsers[userId] = connections;
            }

            isFirstConnection = connections.Count == 0;
            connections.Add(connectionId);
        }
    }
    private bool RemoveConnection(string userId, string connectionId)
    {
        lock (PresenceLock)
        {
            if (!OnlineUsers.TryGetValue(userId, out var connections))
            {
                return false;
            }
            connections.Remove(connectionId);
            if (connections.Count == 0)
            {
                OnlineUsers.Remove(userId);
                return true;
            }
            return false;
        }
    }
    private async Task BroadcastUsersListsAsync()
    {
        string[] onlineUsersIds = [];
        lock (PresenceLock)
        {
            onlineUsersIds = OnlineUsers.Keys.ToArray();
        }
        foreach(string id in onlineUsersIds)
        {
            var users = await GetOnlineUsersAsync(id);
            await Clients.User(id).SendAsync("UsersList", users);
        }
    }

    public override async Task OnConnectedAsync()
    {
        var currentUserId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(currentUserId))
        {
            Context.Abort();
            return;
        }
        try
        {
            var currentUser = await userManager.FindByIdAsync(currentUserId);
            if (currentUser is null)
            {
                Context.Abort();
                return;
            }

            AddConnection(currentUserId, Context.ConnectionId, out bool isFirstConnection);

            var userDto = new OnlineUserDto
            {
                Id = currentUser.Id,
                UserName = currentUser.UserName ?? string.Empty,
                FullName = currentUser.FullName ?? string.Empty,
                ProfileImage = currentUser.ProfileImage,
                IsOnline = true
            };

            if (isFirstConnection)
            {
                await Clients.AllExcept(Context.ConnectionId).SendAsync("NewUserNotification", userDto);
            }

            await BroadcastUsersListsAsync();

            await base.OnConnectedAsync();
        }catch(Exception ex)
        {
            logger.LogError(ex, "Error occurred while connecting user {UserId}", currentUserId);
            RemoveConnection(currentUserId, Context.ConnectionId);
            Context.Abort();
        }
    }
    private async Task<IEnumerable<OnlineUserDto>> GetOnlineUsersAsync(string viewerUserId)
    {
        HashSet<string> onlineUserIds;
        lock (PresenceLock)
        {
            onlineUserIds = OnlineUsers.Keys.ToHashSet();
        }
        return await userManager.Users.Select(u => new OnlineUserDto()
        {
            Id = u.Id,
            FullName = u.FullName ?? string.Empty,
            UserName = u.UserName ?? string.Empty,
            ProfileImage = u.ProfileImage,
            IsOnline = onlineUserIds.Contains(u.Id),
            UnreadCount = chatyDbContext.Messages.Count(m => m.SenderId == u.Id && m.ReceiverId == viewerUserId && !m.IsRead),
        }).OrderByDescending(u => u.IsOnline).ToListAsync();
    }
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var currentUserId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(currentUserId))
            {
                bool wentOffline = RemoveConnection(currentUserId, Context.ConnectionId);
                if (wentOffline)
                {
                    await BroadcastUsersListsAsync();
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while disconnecting user {UserId}", Context.UserIdentifier);
        }
        finally
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
    public async Task<Response<bool>> OnUserType(string receiverId)
    {
        return await ExecuteSafely(async () =>
        {
            var currentUserId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new ChatException("UNAUTHORIZED", "Unauthorized access.");
            
            if (string.IsNullOrWhiteSpace(receiverId))
                throw new ChatException("INVALID_RECEIVER", "Receiver is required.");
            
            if (receiverId == currentUserId)
                throw new ChatException("INVALID_RECEIVER", "You cannot send typing notifications to yourself.");
            
            var receiver = await userManager.FindByIdAsync(receiverId);
            if (receiver is null)
                throw new ChatException("RECEIVER_NOT_FOUND", "Receiver not found.");

            await Clients.User(receiverId).SendAsync("NotifyUserTyping", currentUserId);

            return true;
        });
    }
    public async Task<Response<MessageDto>> SendMessage(MessageDto messageDto)
    {
        return await ExecuteSafely(async () =>
        {
            var currentUserId = Context.UserIdentifier;
            if (string.IsNullOrEmpty(currentUserId))
                throw new ChatException("UNAUTHORIZED", "Unauthorized access.");

            if (messageDto is null)
                throw new ChatException("INVALID_MESSAGE", "Invalid message request.");

            if (string.IsNullOrWhiteSpace(messageDto.Content))
                throw new ChatException("EMPTY_MESSAGE", "Message content is required.");
            
            if (messageDto.Content.Length > 2000)
                throw new ChatException("MESSAGE_TOO_LONG", "Message cannot exceed 2000 characters.");

            if (string.IsNullOrWhiteSpace(messageDto.ReceiverId))
                throw new ChatException("INVALID_RECEIVER", "Message receiver is required.");

            if (messageDto.ReceiverId == currentUserId)
                throw new ChatException("INVALID_RECEIVER", "You cannot send a message to yourself.");

            var receiver = await userManager.FindByIdAsync(messageDto.ReceiverId);
            if (receiver is null)
                throw new ChatException("RECEIVER_NOT_FOUND", "Receiver not found.");

            if (!CanSendMessage(currentUserId)) 
                throw new ChatException("RATE_LIMIT_EXCEEDED", "Too many messages. Please wait before sending again.");

            Message message = new Message
            {
                Content = messageDto.Content,
                SenderId = currentUserId,
                ReceiverId = messageDto.ReceiverId,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
            };
            await chatyDbContext.Messages.AddAsync(message);
            await chatyDbContext.SaveChangesAsync();
            var result = new MessageDto
            {
                Id = message.Id,
                Content = message.Content,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                CreatedAt = message.CreatedAt,
                IsRead = message.IsRead
            };
            await Clients.User(message.ReceiverId).SendAsync("ReceiveNewMessage", result);
            return result;
        });
    }
    public async Task<Response<bool>> LoadCurrentOpenedChatMessages(string otherUserId, int? cursorId = null, DateTime? cursorCreatedAt = null)
    {
        return await ExecuteSafely(async () =>
        {
            string? currentUserId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(currentUserId))
                throw new ChatException("UNAUTHORIZED", "Unauthorized access.");
            
            if (string.IsNullOrWhiteSpace(otherUserId))
                throw new ChatException("INVALID_USER", "User ID is required.");

            if (otherUserId == currentUserId)
                throw new ChatException("INVALID_USER", "Invalid chat user.");

            if (cursorId.HasValue != cursorCreatedAt.HasValue || cursorId.HasValue && cursorId.Value <= 0)
                throw new ChatException("INVALID_CURSOR", "Invalid message cursor.");

            var otherUser = await userManager.FindByIdAsync(otherUserId);
            if (otherUser is null)
                throw new ChatException("USER_NOT_FOUND", "User not found.");

            const int pageSize = 10;
            
            var query = chatyDbContext.Messages
            .Where(m =>
                (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                (m.SenderId == otherUserId && m.ReceiverId == currentUserId));
            
            if(cursorId.HasValue && cursorCreatedAt.HasValue)
            {
                query = query.Where(m => m.CreatedAt < cursorCreatedAt.Value || (m.CreatedAt == cursorCreatedAt.Value && m.Id < cursorId.Value));
            }

            List<MessageDto> messages = await query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(pageSize + 1)
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .Select(m => new MessageDto
            {
                Id = m.Id,
                Content = m.Content,
                CreatedAt = m.CreatedAt,
                IsRead = m.IsRead,
                ReceiverId = m.ReceiverId,
                SenderId = m.SenderId
            })
            .ToListAsync();

            bool hasMore = messages.Count > pageSize;
            if(hasMore) messages.RemoveAt(0);

            var oldestMessage = messages.FirstOrDefault();
            
            var unreadMessages = messages
            .Where(m =>
                m.SenderId == otherUserId &&
                m.ReceiverId == currentUserId &&
                !m.IsRead)
            .Select(m => m.Id).ToList();
            if(unreadMessages.Count > 0)
            {
                await chatyDbContext.Messages.Where(m => unreadMessages.Contains(m.Id))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(m => m.IsRead, true)
                );

                foreach(MessageDto message in messages)
                {
                    if (unreadMessages.Contains(message.Id))
                    {
                        message.IsRead = true;
                    }
                }
            }

            MessagePageDto messagePageDto = new()
            {
                Messages = messages,
                HasMore = hasMore,
                NextCursorCreatedAt = oldestMessage?.CreatedAt,
                NextCursorId = oldestMessage?.Id
            };
            
            await Clients.Caller.SendAsync("ReceiveMessages", messagePageDto);

            return true;
        });
    }
}
