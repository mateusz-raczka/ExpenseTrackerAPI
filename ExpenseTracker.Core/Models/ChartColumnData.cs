namespace ExpenseTracker.Core.Models
{
    public class ChartColumnData
    {
        public string Column { get; set; } = string.Empty;
        public decimal TotalIncomes { get; set; }
        public decimal TotalExpenses { get; set; }
    }
}