using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ISessionStorageService
    {
        UserData UserData { get; }
        void UpdateUserData(UserData userData);
    }
}
