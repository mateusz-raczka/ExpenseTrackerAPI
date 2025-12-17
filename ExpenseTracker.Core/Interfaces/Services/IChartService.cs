using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IChartService
    {
        public Task<ChartData> GetChartDataAsync(PeriodTypes periodType, Guid targetCurrencyTypeId);
    }
}
