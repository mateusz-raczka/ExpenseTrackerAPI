using ExpenseTracker.Core.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Core.Entities
{
    public class Settings : AuditableEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid CurrencyTypeId { get; set; }

        // Navigation properties
        [ForeignKey(nameof(CurrencyTypeId))]
        public CurrencyType CurrencyType { get; set; }
    }
}
