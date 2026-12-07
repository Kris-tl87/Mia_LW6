using System.Security.Claims;
using завдання2.Models;

namespace завдання2.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user, out DateTime expiresAt);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
