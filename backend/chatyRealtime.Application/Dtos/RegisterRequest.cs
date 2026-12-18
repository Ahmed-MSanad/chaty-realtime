using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
namespace chatyRealtime.Application.Dtos;

public class RegisterRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName {get;set;} = string.Empty;
    [Required]
    [EmailAddress]
    public string Email {get;set;} = string.Empty;
    [Required]
    [MinLength(8)]
    public string Password {get;set;} = string.Empty;
    [Required]
    public string UserName {get;set;} = string.Empty;
    public IFormFile? ProfileImage {get;set;}
}
