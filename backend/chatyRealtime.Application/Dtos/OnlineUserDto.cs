namespace chatyRealtime.Application.Dtos;

public class OnlineUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
    public bool IsOnline { get; set; }
    public int UnreadCount { get; set; }
    public string ConnectionId { get; set; } = string.Empty;
}
