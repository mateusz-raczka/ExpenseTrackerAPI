using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Models
{
    public class Auth
    {
        public UserData User { get; set; }
        public Settings Settings { get; set; }
        public JwtToken AccessToken { get; set; }
        public RefreshToken RefreshToken { get; set; }
    }
}
