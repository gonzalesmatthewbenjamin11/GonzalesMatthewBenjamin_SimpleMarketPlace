// Models/User.cs
using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.Models
{
    // Represents a simple application user (Seller or Buyer)
    public class User
    {
        // Primary key
        public int Id { get; set; }

        // Email is unique and must be a Gmail address
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // We store a SHA256 hash for the password (demo-only)
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Display name used across the UI
        [Required, StringLength(50)]
        public string DisplayName { get; set; } = string.Empty;

        // Items listed by this user (if seller)
        public List<Item> Items { get; set; } = new();

        // Notifications for this user
        public List<Notification> Notifications { get; set; } = new();
    }
}
