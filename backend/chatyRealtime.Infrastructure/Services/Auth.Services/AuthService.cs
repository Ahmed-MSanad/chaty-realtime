using System.Security.Claims;
using chatyRealtime.Application.Dtos;
using chatyRealtime.Application.GlobalExceptions;
using chatyRealtime.Application.Interfaces;
using chatyRealtime.Application.Interfaces.Upload.Interfaces;
using chatyRealtime.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using ValidationException = chatyRealtime.Application.GlobalExceptions.ValidationException;

namespace chatyRealtime.Infrastructure.Services.Auth.Services;

public class AuthService(UserManager<AppUser> userManager, 
                        IHttpContextAccessor httpContextAccessor,
                        IJwtTokenService jwtTokenService,
                        IFileUploadService fileUploadService) : IAuthService
{
    public async Task<Response<string>> RegisterAsync(RegisterRequest registerRequest)
    {
        if (registerRequest is null)
            throw new ValidationException(["Invalid registration request."]);

        var user = await userManager.FindByEmailAsync(registerRequest.Email);
        if(user is not null)
            throw new ConflictException("Email is already registered. Please use another email.");

        user = new AppUser
        {
            Email = registerRequest.Email,
            FullName = registerRequest.FullName,
            UserName = registerRequest.UserName,
        };

        var result = await userManager.CreateAsync(user, registerRequest.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.GroupBy(error => error.Code)
                .ToDictionary(group => group.Key,group => group.Select(error => error.Description).ToArray());
            throw new ValidationException(errors);
        }

        if (registerRequest.ProfileImage is null)
            return Response<string>.Success("", "User created successfully!");

        try
        {
            string pictureName = await fileUploadService.UploadAsync(registerRequest.ProfileImage);
            user.ProfileImage = $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}/uploads/{pictureName}";
            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = result.Errors.GroupBy(error => error.Code)
                .ToDictionary(group => group.Key,group => group.Select(error => error.Description).ToArray());
                throw new ValidationException(errors);
            }
        }
        catch(ValidationException)
        {
            await userManager.DeleteAsync(user);
            throw;
        }
        catch (ArgumentException ex)
        {
            await userManager.DeleteAsync(user);

            throw new ValidationException(
                new Dictionary<string, string[]>
                {
                    ["ProfileImage"] = [ex.Message]
                }
            );
        }
        catch
        {
            await userManager.DeleteAsync(user);
            throw;
        }

        return Response<string>.Success("", "User Created Successfully.");
    }

    public async Task<Response<string>> LoginAsync(LoginRequest loginRequest)
    {
        if(loginRequest is null)
            throw new ValidationException(["Invalid login request."]);
        
        var user = await userManager.FindByEmailAsync(loginRequest.Email);
        if(user is null || !await userManager.CheckPasswordAsync(user, loginRequest.Password))
            throw new UnauthorizedException("Invalid email or password.");
        
        string token = jwtTokenService.GenerateJwtToken(user.Id, user.Email!, user.FullName!);

        return Response<string>.Success(token, "Logged in Successfully.");
    }

    public async Task<Response<UserProfile>> GetProfileAsync()
    {
        var currentlyLoggedInUserId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentlyLoggedInUserId))
            throw new UnauthorizedException("User authentication is required.");
        
        var currentlyLoggedInUser = await userManager.FindByIdAsync(currentlyLoggedInUserId);
        if (currentlyLoggedInUser is null)
            throw new NotFoundException("User profile was not found.");
        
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
