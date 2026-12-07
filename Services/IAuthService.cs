using завдання2.Dtos;

namespace завдання2.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, string? authorizationHeader);
        Task<UserResponseDto> GetCurrentUserAsync(string userId);
    }
}
