using System.Security.Claims;
using AutoMapper;
using Microsoft.Extensions.Options;
using завдання2.Data;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Models;
using завдання2.Repositories;

namespace завдання2.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly IMapper _mapper;

        public AuthService(
            IUserRepository users,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IOptions<JwtSettings> jwtOptions,
            IMapper mapper)
        {
            _users = users;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _jwtSettings = jwtOptions.Value;
            _mapper = mapper;
        }

        public async Task<UserResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existing = await _users.GetByEmailAsync(request.Email);
            if (existing is not null)
                throw new ConflictException($"Користувач із email '{request.Email.Trim().ToLowerInvariant()}' уже існує.");

            var user = _mapper.Map<User>(request);
            user.PasswordHash = _passwordHasher.HashPassword(request.Password);
            user.Role = UserRole.User;

            var created = await _users.CreateAsync(user);
            return _mapper.Map<UserResponseDto>(created);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _users.GetByEmailAsync(request.Email);
            if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedException("Неправильна електронна пошта або пароль.");

            return await IssueTokensAsync(user);
        }

        public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, string? authorizationHeader)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new BadRequestException("Refresh token є обов'язковим.");

            string? accessToken = !string.IsNullOrWhiteSpace(request.AccessToken)
                ? request.AccessToken.Trim()
                : ExtractBearerToken(authorizationHeader);

            User? user;
            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                var principal = _tokenService.GetPrincipalFromExpiredToken(accessToken);
                string? userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (principal is null || string.IsNullOrWhiteSpace(userId))
                    throw new UnauthorizedException("Некоректний access token.");

                user = await _users.GetByIdAsync(userId);
            }
            else
            {
                user = await _users.GetByRefreshTokenAsync(request.RefreshToken);
            }

            if (user is null ||
                string.IsNullOrEmpty(user.RefreshToken) ||
                !string.Equals(user.RefreshToken, request.RefreshToken, StringComparison.Ordinal) ||
                user.RefreshTokenExpiryTime is null ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new UnauthorizedException("Недійсний або прострочений refresh token.");
            }

            // Ротація refresh token: старий одразу замінюється новим у БД
            return await IssueTokensAsync(user);
        }

        public async Task<UserResponseDto> GetCurrentUserAsync(string userId)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user is null)
                throw new NotFoundException("Користувача не знайдено.");

            return _mapper.Map<UserResponseDto>(user);
        }

        private async Task<AuthResponseDto> IssueTokensAsync(User user)
        {
            string accessToken = _tokenService.GenerateAccessToken(user, out var accessExpiresAt);
            string refreshToken = _tokenService.GenerateRefreshToken();
            DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = refreshExpiresAt;

            var updated = await _users.UpdateAsync(user);
            if (!updated)
                throw new ConflictException("Не вдалося оновити сесію користувача.");

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = accessExpiresAt,
                RefreshTokenExpiresAt = refreshExpiresAt,
                User = _mapper.Map<UserResponseDto>(user)
            };
        }

        private static string? ExtractBearerToken(string? authorizationHeader)
        {
            if (string.IsNullOrWhiteSpace(authorizationHeader))
                return null;

            const string prefix = "Bearer ";
            return authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? authorizationHeader[prefix.Length..].Trim()
                : null;
        }
    }
}
