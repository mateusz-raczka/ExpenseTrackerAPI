using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Shared;

namespace ExpenseTracker.Core.Models
{
    public class CategoryBudgetCalculated : AuditableEntity
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public decimal MaxAmount { get; set; }
        public PeriodType PeriodType { get; set; }
        public Category Category { get; set; }
        public CurrencyType CurrencyType { get; set; }
    }
}
