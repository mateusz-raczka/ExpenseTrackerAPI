using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.DTO.Request
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
