using ExpenseTracker.Core.Interfaces.Services;
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseTracker.Application.Services
{
    public class CurrencyConversionService : ICurrencyConversionService
    {
        private readonly INbpApiService _nbpApiService;
        private readonly IMemoryCache _memoryCache;

        public CurrencyConversionService(
            INbpApiService nbpApiService,
            IMemoryCache memoryCache
            )
        {
            _nbpApiService = nbpApiService;
            _memoryCache = memoryCache;
        }

        public async Task<decimal> ConvertAsync(decimal amount, string fromCurrencyCode, string toCurrencyCode)
        {
            if (fromCurrencyCode == toCurrencyCode)
                return amount;

            var fromRate = await GetRateAsync(fromCurrencyCode);
            var toRate = await GetRateAsync(toCurrencyCode);

            return amount * (fromRate / toRate);
        }

        private async Task<decimal> GetRateAsync(string currencyCode)
        {
            if (currencyCode == "PLN") return 1;

            var cacheKey = $"ExchangeRate_{currencyCode}";
            if (_memoryCache.TryGetValue(cacheKey, out decimal rate))
                return rate;

            var exchangeRate = await _nbpApiService.GetExchangeRateAsync(currencyCode);
            rate = exchangeRate?.Rates.FirstOrDefault()?.Mid ?? throw new Exception($"No rate for {currencyCode}");

            _memoryCache.Set(cacheKey, rate, TimeSpan.FromHours(1));

            return rate;
        }
    }
}
