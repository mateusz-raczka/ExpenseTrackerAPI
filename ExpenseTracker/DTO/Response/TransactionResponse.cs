using ExpenseTracker.Core.Shared;

namespace ExpenseTracker.DTO.Response
{
    public class TransactionResponse : AuditableEntity
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
        public bool IsExpense { get; set; }
        public CategoryResponse Category { get; set; }
        public CurrencyTypeResponse CurrencyType { get; set; }
        public TransactionMethodResponse TransactionMethod { get; set; }
    }
}
