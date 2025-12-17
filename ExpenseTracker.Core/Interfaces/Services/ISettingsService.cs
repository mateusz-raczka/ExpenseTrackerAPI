using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ISettingsService
    {
        Task<Settings?> GetUserSettings();
        Task<Settings> CreateSettingsAsync(Settings settings);
        Task<Settings> UpdateSettingsAsync(Settings settings, Guid settingsId);
        Task SaveAsync();
    }
}