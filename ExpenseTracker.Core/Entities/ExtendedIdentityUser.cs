using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Core.Entities
{
    public class ExtendedIdentityUser : IdentityUser
    {
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiry { get; set; }
        public Guid? SettingsId { get; set; }

        // Navigation properties
        [ForeignKey(nameof(SettingsId))]
        public Settings? Settings { get; set; }
    }
}
