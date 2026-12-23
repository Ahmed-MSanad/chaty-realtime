using chatyRealtime.Application.Dtos;
using chatyRealtime.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace chatyRealtime.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        [EnableRateLimiting("RegisterPolicy")]
        public async Task<IActionResult> Register([FromForm] RegisterRequest registerRequest)
        {
            var result = await authService.RegisterAsync(registerRequest);
            if (!result._isSucceeded)
                return BadRequest(result);
            return Ok(result);
        }
        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login([FromForm] LoginRequest loginRequest)
        {
            var result = await authService.LoginAsync(loginRequest);
            if(!result._isSucceeded)
                return Unauthorized(result);
            return Ok(result);
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            var result = await authService.GetProfileAsync();
            if(!result._isSucceeded)
                return NotFound(result);
            return Ok(result);
        }
    }
}
