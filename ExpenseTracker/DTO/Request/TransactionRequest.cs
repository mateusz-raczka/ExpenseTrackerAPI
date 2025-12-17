namespace ExpenseTracker.DTO.Request
{
    public class TransactionRequest
    {
        public decimal Value { get; set; }
        public bool IsExpense { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid CurrencyTypeId { get; set; }
        public Guid TransactionMethodId { get; set; }
    }
}
