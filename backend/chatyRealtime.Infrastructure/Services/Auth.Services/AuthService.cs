using System.Security.Claims;
using chatyRealtime.Application.Dtos;
using chatyRealtime.Application.Interfaces;
using chatyRealtime.Application.Interfaces.Upload.Interfaces;
using chatyRealtime.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace chatyRealtime.Infrastructure.Services.Auth.Services;

public class AuthService(UserManager<AppUser> userManager, 
                        IHttpContextAccessor httpContextAccessor,
                        IJwtTokenService jwtTokenService,
                        IFileUploadService fileUploadService) : IAuthService
{
    public async Task<Response<string>> RegisterAsync(RegisterRequest registerRequest)
    {
        var user = await userManager.FindByEmailAsync(registerRequest.Email);
        if(user is not null)
            return Response<string>.Failure("User already exit. Try use another Email!");

        if(registerRequest.ProfileImage is null)
            return Response<string>.Failure("Profile Image is required!");

        string pictureName = await fileUploadService.UploadAsync(registerRequest.ProfileImage);

        user = new AppUser
        {
            Email = registerRequest.Email,
            FullName = registerRequest.FullName,
            UserName = registerRequest.UserName,
            ProfileImage = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}/uploads/{pictureName}",
        };
        
        var result = await userManager.CreateAsync(user, registerRequest.Password);
        if(!result.Succeeded)
            return Response<string>.Failure(result.Errors.Select(e => e.Description).FirstOrDefault());

        return Response<string>.Success("", "User Created Successfully 😃🌟!");
    }

    public async Task<Response<string>> LoginAsync(LoginRequest loginRequest)
    {
        if(loginRequest is null)
            Response<string>.Failure("Invalid login request!");
        
        var user = await userManager.FindByEmailAsync(loginRequest!.Email);
        if(user is null)
            return Response<string>.Failure("User isn't exist! Please register first!");
        
        var isPasswordTrue = await userManager.CheckPasswordAsync(user, loginRequest.Password);
        if(!isPasswordTrue)
            return Response<string>.Failure("Login Failed! Email or Password is wrong. Please Try again!");
        
        string token = jwtTokenService.GenerateJwtToken(user.Id, user.Email!, user.FullName!);

        return Response<string>.Success(token, "Logged in Successfully 🌟😃");
    }

    public async Task<Response<UserProfile>> GetProfileAsync()
    {
        var currentlyLoggedInUserId = Guid.Parse(httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new Exception("Can't get user id"));
        var currentlyLoggedInUser = await userManager.FindByIdAsync(currentlyLoggedInUserId.ToString());
        if (currentlyLoggedInUser is null)
            return Response<UserProfile>.Failure("User not found!");
        UserProfile userProfile = new UserProfile
        {
            Email = currentlyLoggedInUser.Email!,
            FullName = currentlyLoggedInUser.FullName!,
            ProfileImage = currentlyLoggedInUser.ProfileImage!,
            UserName = currentlyLoggedInUser.UserName!
        };
        return Response<UserProfile>.Success(userProfile, "User profile fetched successfully!");
    }
}
