using chatyRealtime.Application.Dtos;
using chatyRealtime.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace chatyRealtime.API.Controllers
{
    public class AuthController(IAuthService authService) : ApiController
    {
        [HttpPost("register")]
        [EnableRateLimiting("RegisterPolicy")]
        public async Task<IActionResult> Register([FromForm] RegisterRequest registerRequest)
        {
            var result = await authService.RegisterAsync(registerRequest);
            return Ok(result);
        }
        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login([FromForm] LoginRequest loginRequest)
        {
            var result = await authService.LoginAsync(loginRequest);
            return Ok(result);
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            var result = await authService.GetProfileAsync();
            return Ok(result);
        }
    }
}
