using ExpenseTracker.Core.Constants;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ExpenseTracker.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ExtendedIdentityUser> _userManager;

        private readonly string[] _roles =
        {
            ApplicationRoles.OWNER,
            ApplicationRoles.ADMIN,
            ApplicationRoles.USER
        };

        public TokenService(
            IConfiguration configuration,
            UserManager<ExtendedIdentityUser> userManager
            )
        {
            _jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            _configuration = configuration;
            _userManager = userManager;
        }

        public JwtToken GenerateJwtToken(ExtendedIdentityUser user)
        {
            if (user is null)
                throw new ApplicationException("Invalid user data - Cannot generate jwt token");

            var userRole = ApplicationRoles.USER;

            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Secret"]);

            if (!_roles.Contains(ApplicationRoles.USER)) throw new UnauthorizedAccessException("Invalid role.");

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, userRole)
            };

            var expireMinutesStr = _configuration["JwtSettings:ExpireMinutes"];

            if (!int.TryParse(expireMinutesStr, out var expireMinutes))
            {
                throw new ApplicationException("Invalid or missing JWT expiration time in configuration");
            }

            var expireDate = DateTime.UtcNow.AddMinutes(expireMinutes);

            var identity = new ClaimsIdentity(claims);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                Subject = identity,
                Expires = expireDate,
                SigningCredentials =
                    new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var jwtSecurityToken = _jwtSecurityTokenHandler.CreateJwtSecurityToken(tokenDescriptor);

            var token = new JwtToken()
            {
                ExpireDate = expireDate,
                Value = _jwtSecurityTokenHandler.WriteToken(jwtSecurityToken)
            };

            return token;
        }

        public RefreshToken GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            var expireDaysStr = _configuration["JwtSettings:RefreshTokenExpireDays"];

            if (!int.TryParse(expireDaysStr, out var expireDays))
            {
                throw new ApplicationException("Invalid or missing refresh token expiration time in configuration");
            }

            return new RefreshToken
            {
                ExpireDate = DateTime.UtcNow.AddDays(expireDays),
                Value = Convert.ToBase64String(randomBytes)
            };
        }

        public async Task<Auth> RefreshToken(string refreshToken, string accessToken)
        {
            var userPrincipal = GetPrincipalFromExpiredToken(accessToken);

            var userIdClaim = userPrincipal.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
                throw new ApplicationException("Invalid or missing user ID in access token");

            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new ApplicationException("Refresh token is not valid");

            var newAccessToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken.Value;
            user.RefreshTokenExpiry = newRefreshToken.ExpireDate;

            var userUpdateResult = await _userManager.UpdateAsync(user);

            if (!userUpdateResult.Succeeded)
            {
                throw new ApplicationException("Failed to update user with new refresh token");
            }

            var userData = new UserData()
            {
                Id = Guid.Parse(user.Id),
                Email = user.Email,
                Name = user.UserName
            };

            var auth = new Auth()
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                User = userData
            };

            return auth;
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string? token)
        {
            var jwtSecret = _configuration["JwtSettings:Secret"];

            try
            {
                var claimsPrincipal = _jwtSecurityTokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _configuration["JwtSettings:Issuer"],
                    ValidAudience = _configuration["JwtSettings:Audience"],
                    ValidateLifetime = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                }, out SecurityToken validatedToken);

                return claimsPrincipal;
            }
            catch (Exception)
            {
                throw new UnauthorizedAccessException("Invalid token.");
            }
        }
    }
}
