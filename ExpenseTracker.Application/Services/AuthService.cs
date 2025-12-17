using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ExtendedIdentityUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ISessionStorageService _sessionStorageService;

    public AuthService(
        UserManager<ExtendedIdentityUser> userManager,
        ITokenService tokenService,
        ISessionStorageService sessionStorageService
    )
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _sessionStorageService = sessionStorageService;
    }

    public async Task<Auth> LoginAsync(Login login)
    {
        var user = await _userManager.FindByEmailAsync(login.Email);

        if (user == null)
        {
            throw new ApplicationException("User not found");
        }

        var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, login.Password);

        if (!isPasswordCorrect)
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        var token = _tokenService.GenerateJwtToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken.Value;
        user.RefreshTokenExpiry = refreshToken.ExpireDate;

        try
        {
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                throw new ApplicationException("Failed to update user");
            }
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ApplicationException("Concurrency error updating user");
        }

        var userData = new UserData()
        {
            Id = Guid.Parse(user.Id),
            Name = user.UserName,
            Email = user.Email
        };

        var auth = new Auth()
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            User = userData,
            Settings = user.Settings
        };

        return auth;
    }

    public async Task LogoutAsync()
    {
        var userData = _sessionStorageService.UserData;

        if (userData == null)
        {
            throw new ApplicationException("User data is not available in context.");
        }

        var userId = userData.Id;

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            throw new ApplicationException("User not found");
        }

        user.RefreshToken = "";
        user.RefreshTokenExpiry = DateTime.MinValue;

        try
        {
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                throw new ApplicationException("Failed to update user");
            }
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ApplicationException("Concurrency error updating user");
        }
    }
}
