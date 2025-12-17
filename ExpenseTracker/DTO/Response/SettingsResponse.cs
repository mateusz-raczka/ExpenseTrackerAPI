namespace ExpenseTracker.DTO.Response
{
    public class SettingsResponse
    {
        public Guid Id { get; set; }
        public CurrencyTypeResponse CurrencyType { get; set; }
    }
}
