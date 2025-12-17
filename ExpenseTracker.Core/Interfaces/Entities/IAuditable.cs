namespace ExpenseTracker.Core.Interfaces.Entities
{
    public interface IAuditable
    {
        Guid CreatedBy { get; set; }
        DateTime? LastModifiedDate { get; set; }
        DateTime CreatedDate { get; set; }
        Guid? LastModifiedBy { get; set; }
    }
}
