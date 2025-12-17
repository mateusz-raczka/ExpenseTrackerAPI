using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Application.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly IGenericRepository<Settings> _settingsRepository;
        private readonly UserManager<ExtendedIdentityUser> _userManager;
        private readonly ISessionStorageService _sessionStorageService;

        public SettingsService(
            IGenericRepository<Settings> settingsRepository,
            ISessionStorageService sessionStorageService,
            UserManager<ExtendedIdentityUser> userManager
            )
        {
            _settingsRepository = settingsRepository ?? throw new ArgumentNullException(nameof(settingsRepository));
            _sessionStorageService = sessionStorageService ?? throw new ArgumentNullException(nameof(sessionStorageService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<Settings?> GetUserSettings()
        {
            var user = await _userManager.FindByIdAsync(_sessionStorageService.UserData.Id.ToString());

            if (user == null)
            {
                throw new ApplicationException("Cannot find user's settings - user was not found");
            }

            return user.Settings;
        }

        public async Task<Settings> CreateSettingsAsync(Settings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            var created = await _settingsRepository.CreateAsync(settings);

            return created;
        }

        public async Task<Settings> UpdateSettingsAsync(Settings settings, Guid settingsId)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            var existing = await _settingsRepository.GetByIdAsync(settingsId);

            if (existing == null)
            {
                throw new ApplicationException("Settings not found.");
            }

            existing.CurrencyTypeId = settings.CurrencyTypeId;

            _settingsRepository.Update(existing);

            return existing;
        }

        public async Task SaveAsync()
        {
            await _settingsRepository.SaveAsync();
        }
    }
}
