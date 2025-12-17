namespace ExpenseTracker.DTO.Response
{
    public class ExchangeRateResponse
    {
        public string Currency { get; set; }
        public string Code { get; set; }
        public decimal Rate { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
}
