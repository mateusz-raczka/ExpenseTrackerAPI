namespace ExpenseTracker.Core.Models
{
    public class PagedResult<T> : PagedResultBase where T : class
    {
        public IEnumerable<T> Results { get; set; } = new List<T>();
    }

}
