namespace ExpenseTracker.DTO.Response
{
    public class ChartDataResponse
    {
        public string PeriodType { get; set; }
        public List<ChartColumnDataResponse> Data { get; set; }
    }
}
