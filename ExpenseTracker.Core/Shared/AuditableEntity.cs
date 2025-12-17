using ExpenseTracker.Core.Interfaces.Entities;

namespace ExpenseTracker.Core.Shared
{
    public class AuditableEntity : IAuditable
    {
        public Guid CreatedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }
}
