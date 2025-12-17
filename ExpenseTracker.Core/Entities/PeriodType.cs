namespace ExpenseTracker.Core.Entities
{
    public class PeriodType
    {
        public Guid Id { get; set; }
        public PeriodTypes Name { get; set; }
    }

    public enum PeriodTypes
    {
        Weekly,
        Monthly,
        Quarterly,
        SemiAnnually,
        Yearly
    }
}
