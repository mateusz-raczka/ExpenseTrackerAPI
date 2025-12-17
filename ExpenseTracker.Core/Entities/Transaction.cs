using ExpenseTracker.Core.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Core.Entities
{
    public class Transaction : AuditableEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public decimal Value { get; set; }
        public bool IsExpense { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid CurrencyTypeId { get; set; }
        public Guid TransactionMethodId { get; set; }

        // Navigation properties
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
        [ForeignKey(nameof(CurrencyTypeId))]
        public CurrencyType CurrencyType { get; set; }
        [ForeignKey(nameof(TransactionMethodId))]
        public TransactionMethod TransactionMethod { get; set; }
    }
}
