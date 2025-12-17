using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface INbpApiService
    {
        Task<ExchangeRate?> GetExchangeRateAsync(string currencyCode);
    }
}
