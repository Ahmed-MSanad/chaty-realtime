namespace chatyRealtime.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateJwtToken(
        string userId,
        string email,
        string fullName
    );
}
