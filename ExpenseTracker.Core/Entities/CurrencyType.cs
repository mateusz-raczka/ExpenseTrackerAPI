namespace ExpenseTracker.Core.Entities
{
    public class CurrencyType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        // Navigation properties
        public List<Transaction> Transaction { get; set; }
    }
}
