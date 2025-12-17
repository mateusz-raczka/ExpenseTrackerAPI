using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Application.Services
{
    public class InitializeUserService : IInitializeUserService
    {
        private readonly ISessionStorageService _sessionStorageService;
        private readonly ICategoryService _categoryService;
        private readonly ICurrencyTypeService _currencyTypeService;
        private readonly ISettingsService _settingsService;


        public InitializeUserService(
            ISessionStorageService userClaimsService,
            ICategoryService categoryService,
            ICurrencyTypeService currencyTypeService,
            ISettingsService settingsService
        )
        {
            _sessionStorageService = userClaimsService;
            _categoryService = categoryService;
            _currencyTypeService = currencyTypeService;
            _settingsService = settingsService;
        }

        public void InitializeSession(UserData userData)
        {
            _sessionStorageService.UpdateUserData(userData);
        }

        public async Task SeedDefaultData()
        {
            await SeedDefaultCategories();
        }

        public async Task<Settings> CreateDefaultSettings()
        {
            var defaultCurrencyType = await GetDefaultCurrencyType();

            var settingsModel = new Settings
            {
                CurrencyTypeId = defaultCurrencyType.Id,
            };

            var settings = await _settingsService.CreateSettingsAsync(settingsModel);

            if (settings == null)
            {
                throw new ApplicationException("Failed to create settings during user registration");
            }

            await _settingsService.SaveAsync();

            return settings;
        }

        private async Task<CurrencyType> GetDefaultCurrencyType()
        {
            var DEFAULT_CURRENCY_TYPE_NAME = "PLN";
            var filteredCurrencyTypes = await _currencyTypeService.GetAllCurrencyTypesAsync(
                filter: (currencyType) => currencyType.Name == DEFAULT_CURRENCY_TYPE_NAME, orderBy: null
                );

            var defaultCurrencyType = filteredCurrencyTypes.FirstOrDefault();

            if (defaultCurrencyType == null)
            {
                throw new ApplicationException($"Unable to create default settings. Currency type with name '{DEFAULT_CURRENCY_TYPE_NAME}' was not found.");
            }

            return defaultCurrencyType;
        }

        private async Task SeedDefaultCategories()
        {
            var categories = new List<Category>()
            {
                new() { Id = Guid.NewGuid(), Name = "Unknown", IconId = 0 },
                new() { Id = Guid.NewGuid(), Name = "Fuel", IconId = 1 },
                new() { Id = Guid.NewGuid(), Name = "Travel", IconId = 2 },
                new() { Id = Guid.NewGuid(), Name = "Transport", IconId = 3 },
                new() { Id = Guid.NewGuid(), Name = "Health", IconId = 4 },
                new() { Id = Guid.NewGuid(), Name = "Gift", IconId = 5 },
                new() { Id = Guid.NewGuid(), Name = "Groceries", IconId = 6 },
                new() { Id = Guid.NewGuid(), Name = "Maintenance", IconId = 7 },
                new() { Id = Guid.NewGuid(), Name = "Education", IconId = 8 },
                new() { Id = Guid.NewGuid(), Name = "Entertainment", IconId = 9 },
                new() { Id = Guid.NewGuid(), Name = "Rent", IconId = 10 },
                new() { Id = Guid.NewGuid(), Name = "Mortgage", IconId = 11 },
            };

            foreach (var category in categories)
            {
                await _categoryService.AddCategoryAsync(category);
            };

            await _categoryService.SaveAsync();
        }
    }
}
