namespace ExpenseTracker.DTO.Response
{
    public class ChartColumnDataResponse
    {
        public string Column { get; set; } = string.Empty;
        public decimal TotalIncomes { get; set; }
        public decimal TotalExpenses { get; set; }
    }
}