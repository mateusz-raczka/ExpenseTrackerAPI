using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Models
{
    public class ChartData
    {
        public PeriodTypes PeriodType { get; set; }
        public List<ChartColumnData> Data { get; set; }
    }
}