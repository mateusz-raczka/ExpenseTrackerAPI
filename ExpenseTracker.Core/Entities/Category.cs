using ExpenseTracker.Core.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Core.Entities
{
    public class Category : AuditableEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int IconId { get; set; }

        // Navigation properties
        public List<Transaction> Transactions { get; set; }
        public List<CategoryBudget> CategoryBudgets { get; set; }
    }
}
