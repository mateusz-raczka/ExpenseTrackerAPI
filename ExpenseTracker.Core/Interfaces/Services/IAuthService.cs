using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<Auth> LoginAsync(Login login);
        Task LogoutAsync();
    }
}
