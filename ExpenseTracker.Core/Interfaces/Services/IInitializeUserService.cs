using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IInitializeUserService
    {
        void InitializeSession(UserData userData);
        Task<Settings> CreateDefaultSettings();
        Task SeedDefaultData();
    }
}
