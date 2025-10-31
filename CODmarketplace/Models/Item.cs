using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.Models
{
    // Represents an item listed for sale
    public class Item
    {
        public int Id { get; set; }

        // Short title shown on cards
        [Required, StringLength(80)]
        public string Title { get; set; } = string.Empty;

        // Description shown on details page and card
        [Required, StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Price (PHP). Decimal type used for currency.
        [Range(0, 999999)]
        public decimal Price { get; set; }

        // Optional image URL (or uploaded file path)
        [StringLength(300)]
        public string? ImageUrl { get; set; }

        // Foreign key to seller
        public int SellerId { get; set; }
        public User Seller { get; set; } = null!;

        // 🔑 New property: track if the item has been sold
        public bool IsSold { get; set; } = false;
    }
}
