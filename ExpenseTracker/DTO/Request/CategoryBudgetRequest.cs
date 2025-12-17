namespace ExpenseTracker.DTO.Request
{
    public class CategoryBudgetRequest
    {
        public Guid CategoryId { get; set; }
        public Guid CurrencyTypeId { get; set; }
        public Guid PeriodTypeId { get; set; }
        public decimal MaxAmount { get; set; }
    }
}
