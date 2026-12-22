namespace chatyRealtime.Application.Dtos;

public class UserProfile
{
    public string FullName {get;set;} = string.Empty;
    public string UserName {get;set;} = string.Empty;
    public string? ProfileImage {get;set;} = string.Empty;
    public string Email {get;set;} = string.Empty;
    public string Id { get; set; } = string.Empty;
}
