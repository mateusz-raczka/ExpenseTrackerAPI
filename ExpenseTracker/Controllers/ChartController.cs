using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ChartController : ControllerBase
    {
        private readonly IChartService _chartService;
        private readonly IMapper _mapper;

        public ChartController(
            IMapper mapper,
            IChartService chartService
        )
        {
            _mapper = mapper;
            _chartService = chartService;
        }

        [HttpGet("{periodType}")]
        public async Task<ChartDataResponse> GetByPeriodType(string periodType, [FromQuery] Guid targetCurrencyTypeId)
        {
            if (!Enum.TryParse<PeriodTypes>(periodType, true, out var parsedPeriodType))
            {
                throw new ArgumentException($"Invalid period type: {periodType}");
            }

            var chartData = await _chartService.GetChartDataAsync(parsedPeriodType, targetCurrencyTypeId);
            var response = _mapper.Map<ChartDataResponse>(chartData);

            return response;
        }
    }
}
