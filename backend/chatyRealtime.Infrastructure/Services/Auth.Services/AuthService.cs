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

        user = new AppUser
        {
            Email = registerRequest.Email,
            FullName = registerRequest.FullName,
            UserName = registerRequest.UserName,
        };

        var result = await userManager.CreateAsync(user, registerRequest.Password);
        if(!result.Succeeded)
            return Response<string>.Failure(string.Join(" | ", result.Errors.Select(e => e.Description)));

        if (registerRequest.ProfileImage is null)
            return Response<string>.Success("", "User created successfully!");

        try
        {
            string pictureName = await fileUploadService.UploadAsync(registerRequest.ProfileImage);
            user.ProfileImage = $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}/uploads/{pictureName}";
            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return Response<string>.Failure(string.Join(" | ", updateResult.Errors.Select(e => e.Description)));
            }
        }
        catch
        {
            await userManager.DeleteAsync(user);
            return Response<string>.Failure("Registration failed because the profile image upload failed.");
        }

        return Response<string>.Success("", "User Created Successfully 😃🌟!");
    }

    public async Task<Response<string>> LoginAsync(LoginRequest loginRequest)
    {
        if(loginRequest is null)
            return Response<string>.Failure("Invalid login request!");
        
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
        var currentlyLoggedInUserId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentlyLoggedInUserId))
            return Response<UserProfile>.Failure("User ID not found!");
        
        var currentlyLoggedInUser = await userManager.FindByIdAsync(currentlyLoggedInUserId);
        if (currentlyLoggedInUser is null)
            return Response<UserProfile>.Failure("User not found!");
        
        UserProfile userProfile = new UserProfile
        {
            Email = currentlyLoggedInUser.Email!,
            FullName = currentlyLoggedInUser.FullName!,
            ProfileImage = currentlyLoggedInUser.ProfileImage,
            UserName = currentlyLoggedInUser.UserName!,
            Id = currentlyLoggedInUser.Id
        };
        return Response<UserProfile>.Success(userProfile, "User profile fetched successfully!");
    }
}
