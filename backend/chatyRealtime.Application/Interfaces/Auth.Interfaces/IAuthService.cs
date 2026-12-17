using chatyRealtime.Application.Dtos;

namespace chatyRealtime.Application.Interfaces;

public interface IAuthService
{
    Task<Response<string>> RegisterAsync(RegisterRequest registerRequest);
    Task<Response<string>> LoginAsync(LoginRequest loginRequest);
    Task<Response<UserProfile>> GetProfileAsync();
}
