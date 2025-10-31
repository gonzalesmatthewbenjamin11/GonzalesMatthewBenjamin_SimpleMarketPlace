using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.Models
{
    // Defines categories of notifications for styling and logic
    public enum NotificationType
    {
        Info,                // General information
        BuyerActionRequired, // Buyer must take action (e.g. provide address, confirm)
        SellerActionRequired,// Seller must take action (e.g. respond, accept COD)
        System               // System-level messages
    }

    public class Notification
    {
        public int Id { get; set; }

        // Recipient of the notification
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // Short title for clarity in UI
        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        // Main message shown in the notification list
        [Required, StringLength(300)]
        public string Message { get; set; } = string.Empty;

        // Optional link to a related transaction
        public int? TransactionId { get; set; }
        public Transaction? Transaction { get; set; }

        // Type of notification (drives styling and urgency)
        public NotificationType Type { get; set; } = NotificationType.Info;

        // Priority (0 = normal, 1 = high/urgent)
        public int Priority { get; set; } = 0;

        // Whether the user has already read this notification
        public bool IsRead { get; set; } = false;

        // Timestamp of creation (UTC for consistency)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
