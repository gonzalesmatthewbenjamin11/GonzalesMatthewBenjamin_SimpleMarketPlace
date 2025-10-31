using CODmarketplace.Models;

namespace CODmarketplace.Services.Interfaces
{
    // Manages items, transactions, and COD flow
    public interface IMarketService
    {
        // ---------------- Items ----------------
        Task<List<Item>> GetAllItemsAsync();
        Task<Item?> GetItemAsync(int id);
        Task<Item> CreateItemAsync(int sellerId, string title, string description, decimal price, string? imageUrl);

        // 🔑 New item management methods
        Task UpdateItemAsync(Item item);
        Task DeleteItemAsync(int id);
        Task MarkAsSoldAsync(int id);

        // ---------------- Transaction flow ----------------
        Task<Transaction?> MarkInterestAsync(int itemId, int buyerId);
        Task<Transaction?> SellerRespondAsync(int transactionId, int sellerId, bool isAvailable);
        Task<Transaction?> ProvideAddressAsync(int transactionId, int buyerId, string address);
        Task<Transaction?> SellerAcceptAsync(int transactionId, int sellerId);
        Task<Transaction?> BuyerCancelAsync(int transactionId, int buyerId);

        // ---------------- Notifications ----------------
        Task<List<Notification>> GetNotificationsAsync(int userId);
        Task MarkNotificationReadAsync(int notificationId, int userId);
    }
}
