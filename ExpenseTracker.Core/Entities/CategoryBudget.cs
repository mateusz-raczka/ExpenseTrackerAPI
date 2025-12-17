using ExpenseTracker.Core.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Core.Entities
{
    public class CategoryBudget : AuditableEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public Guid CurrencyTypeId { get; set; }
        public Guid PeriodTypeId { get; set; }
        public decimal MaxAmount { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }
        [ForeignKey(nameof(CurrencyTypeId))]
        public CurrencyType CurrencyType { get; set; }
        [ForeignKey(nameof(PeriodTypeId))]
        public PeriodType PeriodType { get; set; }
    }
}
