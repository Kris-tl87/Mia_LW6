using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Services;

namespace завдання2.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            var created = await _authService.RegisterAsync(request);
            return Created($"/api/auth/me", created);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            return Ok(await _authService.LoginAsync(request));
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            string? authHeader = Request.Headers.Authorization.FirstOrDefault();
            return Ok(await _authService.RefreshAsync(request, authHeader));
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserResponseDto>> Me()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedException("Токен не містить ідентифікатора користувача.");

            return Ok(await _authService.GetCurrentUserAsync(userId));
        }
    }
}
