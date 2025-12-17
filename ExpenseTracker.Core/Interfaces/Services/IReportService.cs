using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IReportService
    {
        Task<byte[]> GenerateChartReportExcelAsync(ChartData chartData);
    }
}
