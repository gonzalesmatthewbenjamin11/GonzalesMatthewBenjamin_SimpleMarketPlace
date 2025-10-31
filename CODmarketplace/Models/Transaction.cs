using CODmarketplace.Models;

public class Transaction
{
    public int Id { get; set; }

    public int BuyerId { get; set; }
    public User Buyer { get; set; } = null!;

    public int SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public TransactionStatus Status { get; set; }

    public string? ShippingAddress { get; set; }
    public DateTime? ShipmentDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
