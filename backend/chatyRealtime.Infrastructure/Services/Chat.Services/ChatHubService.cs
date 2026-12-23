using System.Collections.Concurrent;
using chatyRealtime.Application.Dtos;
using chatyRealtime.Domain.Entities;
using chatyRealtime.Infrastructure.Identity;
using chatyRealtime.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace chatyRealtime.Infrastructure.Services.Chat.Services;

[Authorize]
public class ChatHubService(UserManager<AppUser> userManager, ChatyDbContext chatyDbContext) : Hub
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

    public override async Task OnConnectedAsync()
    {
        var currentUserId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(currentUserId))
        {
            Context.Abort();
            return;
        }

        var currentUser = await userManager.FindByIdAsync(currentUserId);
        if (currentUser is null)
        {
            Context.Abort();
            return;
        }

        bool isFirstConnection;
        lock (PresenceLock)
        {
            if(!OnlineUsers.TryGetValue(currentUserId, out var connections))
            {
                connections = [];
                OnlineUsers[currentUserId] = connections;
            }
            isFirstConnection = connections.Count == 0;
            connections.Add(Context.ConnectionId);
        }

        if (isFirstConnection)
        {
            await Clients.AllExcept(Context.ConnectionId).SendAsync("NewUserNotification", currentUser);
        }

        await Clients.All.SendAsync("UsersList", await GetOnlineUsersAsync());

        await base.OnConnectedAsync();
    }
    private async Task<IEnumerable<OnlineUserDto>> GetOnlineUsersAsync()
    {
        var currentUserId = Context.UserIdentifier;
        return await userManager.Users.Select(u => new OnlineUserDto()
        {
            Id = u.Id,
            FullName = u.FullName,
            UserName = u.UserName,
            ProfileImage = u.ProfileImage,
            IsOnline = OnlineUsers.Keys.Contains(u.Id),
            UnreadCount = chatyDbContext.Messages.Count(m => m.SenderId == u.Id && m.ReceiverId == currentUserId && !m.IsRead),
        }).OrderByDescending(u => u.IsOnline).ToListAsync();
    }
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var currentUserId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(currentUserId))
        {
            lock (PresenceLock)
            {
                if(OnlineUsers.TryGetValue(currentUserId, out var connections))
                {
                    connections.Remove(Context.ConnectionId);
                    if(connections.Count == 0)
                    {
                        OnlineUsers.Remove(currentUserId);
                    }
                }
            }
            await Clients.All.SendAsync("UsersList", await GetOnlineUsersAsync());
        }
        await base.OnDisconnectedAsync(exception);
    }
    public async Task OnUserType(string receiverId)
    {
        var currentUserId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(receiverId))
        {
            await Clients.User(receiverId).SendAsync("NotifyUserTyping", currentUserId);
        }
    }
    public async Task SendMessage(MessageDto messageDto)
    {
        var currentUserId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(currentUserId)) throw new HubException("Unauthorized.");

        if (!CanSendMessage(currentUserId)) throw new HubException("Too many messages. Please wait before sending again.");

        if (string.IsNullOrWhiteSpace(messageDto.Content) || string.IsNullOrWhiteSpace(messageDto.ReceiverId)) throw new HubException("Message content and receiver are required.");

        Message message = new Message
        {
            Content = messageDto.Content,
            SenderId = currentUserId,
            ReceiverId = messageDto.ReceiverId,
            CreatedAt = DateTime.Now,
            IsRead = false,
        };
        await chatyDbContext.Messages.AddAsync(message);
        await chatyDbContext.SaveChangesAsync();
        await Clients.User(message.ReceiverId).SendAsync("ReceiveNewMessage", message);
    }
    public async Task LoadCurrentOpenedChatMessages(string otherUserId, int? cursorId = null, DateTime? cursorCreatedAt = null)
    {
        string currentUserId = Context.UserIdentifier!;
        int pageSize = 10;
        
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
        }

        foreach(MessageDto message in messages)
        {
            if (message.SenderId == otherUserId && message.ReceiverId == currentUserId)
            {
                message.IsRead = true;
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
    }
}
