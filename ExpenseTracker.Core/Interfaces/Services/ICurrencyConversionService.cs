namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ICurrencyConversionService
    {
        Task<decimal> ConvertAsync(decimal amount, string fromCurrencyCode, string toCurrencyCode);
    }
}
