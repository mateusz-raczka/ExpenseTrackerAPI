using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IRegisterService
    {
        Task<Auth> RegisterAsync(Register register);
    }
}
