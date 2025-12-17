using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace ExpenseTracker.Application.Services
{
    public class NbpApiService : INbpApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string BaseUrl;

        public NbpApiService(
            HttpClient httpClient,
            IConfiguration configuration
            )
        {
            _httpClient = httpClient;
            _configuration = configuration;

            BaseUrl = _configuration["IntegrationAPIs:ExchangeRate"] ?? throw new ArgumentNullException("Cannot find configration for 'IntegrationAPIs:ExchangeRate'");
        }

        public async Task<ExchangeRate?> GetExchangeRateAsync(string currencyCode)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}{currencyCode}/?format=json");

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException($"NBP API request failed: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var exchangeRate = JsonSerializer.Deserialize<ExchangeRate>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return exchangeRate;
        }
    }
}
