namespace ExpenseTracker.DTO.Request
{
    public class RefreshRequest
    {
        public string refreshToken { get; set; }
        public string accessToken { get; set; }
    }
}
