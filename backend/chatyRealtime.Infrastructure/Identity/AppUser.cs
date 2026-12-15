using Microsoft.AspNetCore.Identity;

namespace chatyRealtime.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public string? FullName {get; set;}
    public string? ProfileImage {get; set;}
}
