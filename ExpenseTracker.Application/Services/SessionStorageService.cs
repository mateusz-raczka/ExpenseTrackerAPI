using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Application.Services
{
    public class SessionStorageService : ISessionStorageService
    {
        public UserData UserData { get; private set; }

        public SessionStorageService()
        {
            UserData = new UserData();
        }

        public void UpdateUserData(UserData userData)
        {
            UserData = userData ?? throw new ArgumentNullException(nameof(userData));
        }
    }
}