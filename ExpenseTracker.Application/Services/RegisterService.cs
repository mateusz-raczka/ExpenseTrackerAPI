using ExpenseTracker.Core.Constants;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<ExtendedIdentityUser> _userManager;
        private readonly IInitializeUserService _initializeUserService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<RegisterService> _logger;

        public RegisterService(
            UserManager<ExtendedIdentityUser> userManager,
            IInitializeUserService initializeUserService,
            ITokenService tokenService,
            ILogger<RegisterService> logger
        )
        {
            _userManager = userManager;
            _initializeUserService = initializeUserService;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<Auth> RegisterAsync(Register register)
        {
            var newUser = await CreateUserAsync(register);

            var userData = new UserData()
            {
                Id = Guid.Parse(newUser.Id),
                Email = newUser.Email,
                Name = newUser.UserName
            };

            _initializeUserService.InitializeSession(userData);
            var defaultSettings = await _initializeUserService.CreateDefaultSettings();
            await _initializeUserService.SeedDefaultData();

            var token = _tokenService.GenerateJwtToken(newUser);
            var refreshToken = _tokenService.GenerateRefreshToken();

            newUser.RefreshToken = refreshToken.Value;
            newUser.RefreshTokenExpiry = refreshToken.ExpireDate;
            newUser.SettingsId = defaultSettings.Id;

            try
            {
                var updateResult = await _userManager.UpdateAsync(newUser);

                if (!updateResult.Succeeded)
                {
                    _logger.LogError("Error updating user: {UserName}, Errors: {Errors}",
                        register.UserName, string.Join(", ", updateResult.Errors.Select(e => e.Description)));
                    throw new ApplicationException("Failed to update user");
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError("Concurrency error updating user: {UserName}, Error: {Error}",
                    register.UserName, ex.Message);
                throw new ApplicationException("Concurrency error updating user");
            }

            var auth = new Auth()
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                User = userData,
                Settings = defaultSettings
            };

            return auth;
        }

        private async Task<ExtendedIdentityUser> CreateUserAsync(Register register)
        {
            var newUser = new ExtendedIdentityUser
            {
                UserName = register.UserName,
                Email = register.Email,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var result = await _userManager.CreateAsync(newUser, register.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(newUser, ApplicationRoles.USER);

                return newUser;
            }

            var errorString = "User creation failed because: ";
            foreach (var error in result.Errors) errorString += " # " + error.Description;
            throw new ApplicationException(errorString);
        }
    }
}