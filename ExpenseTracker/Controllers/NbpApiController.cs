using AutoMapper;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class NbpApiController : ControllerBase
    {
        private readonly INbpApiService _nbpApiService;
        private readonly IMapper _mapper;
        public NbpApiController(
            IMapper mapper,
            INbpApiService nbpApiService
        )
        {
            _mapper = mapper;
            _nbpApiService = nbpApiService;
        }

        [HttpGet("{currencyCode}")]
        public async Task<ExchangeRateResponse> ExchangeRate(string currencyCode)
        {
            var exchangeRateDomain = await _nbpApiService.GetExchangeRateAsync(currencyCode);

            var response = _mapper.Map<ExchangeRateResponse>(exchangeRateDomain);

            return response; 
        }
    }
}
