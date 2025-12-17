using ExpenseTracker.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.DTO.Response;
using AutoMapper;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Application.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly IMapper _mapper;

        public ReportsController(
            IReportService reportService,
            IMapper mapper
            )
        {
            _mapper = mapper;
            _reportService = reportService;
        }

        [HttpPost]
        public async Task<FileContentResult> GenerateChartExcel([FromBody] ChartDataResponse chartDataDto)
        {
            var chartData = _mapper.Map<ChartData>(chartDataDto);

            var fileBytes = await _reportService.GenerateChartReportExcelAsync(chartData);

            var fileName = $"Raport_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";

            return new FileContentResult(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = fileName
            };
        }
    }
}