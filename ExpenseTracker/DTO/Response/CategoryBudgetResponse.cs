using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Shared;

namespace ExpenseTracker.DTO.Response
{
    public class CategoryBudgetResponse : AuditableEntity
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public decimal MaxAmount { get; set; }
        public PeriodTypeResponse PeriodType { get; set; }
        public CategoryResponse Category { get; set; }
        public CurrencyTypeResponse CurrencyType { get; set; }
    }
}
