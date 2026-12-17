using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using chatyRealtime.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace chatyRealtime.Infrastructure.Services.Auth.Services;

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public string GenerateJwtToken(string userId, string email, string fullName)
    {
        var signingCredentials = new SigningCredentials(
            key: new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
            algorithm: SecurityAlgorithms.HmacSha256
        );

        var claims = new[]{
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, fullName),
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            signingCredentials: signingCredentials,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationInMinutes"))
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
