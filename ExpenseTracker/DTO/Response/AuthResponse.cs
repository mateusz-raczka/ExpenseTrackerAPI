using ExpenseTracker.Core.Models;

namespace ExpenseTracker.DTO.Response
{
    public class AuthResponse
    {
        public UserDataResponse User { get; set; }
        public SettingsResponse Settings { get; set; }
        public JwtToken AccessToken { get; set; }
        public RefreshTokenResponse RefreshToken { get; set; }
    }
}
