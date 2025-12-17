using ExpenseTracker.Core.Models;
using ExpenseTracker.Core.Entities;
using System.Security.Claims;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ITokenService
    {
        JwtToken GenerateJwtToken(ExtendedIdentityUser user);
        RefreshToken GenerateRefreshToken();
        Task<Auth> RefreshToken(string refreshToken, string accessToken);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string? token);
    }
}
