using CODmarketplace.Data;
using CODmarketplace.Models;
using CODmarketplace.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CODmarketplace.Services
{
    public class MarketService : IMarketService
    {
        private readonly AppDbContext _db;
        public MarketService(AppDbContext db) => _db = db;

        // ---------------- Items ----------------

        public async Task<List<Item>> GetAllItemsAsync()
            => await _db.Items.Include(i => i.Seller)
                              .OrderByDescending(i => i.Id)
                              .ToListAsync();

        public async Task<Item?> GetItemAsync(int id)
            => await _db.Items.Include(i => i.Seller)
                              .FirstOrDefaultAsync(i => i.Id == id);

        public async Task<Item> CreateItemAsync(int sellerId, string title, string description, decimal price, string? imageUrl)
        {
            var item = new Item
            {
                Title = title,
                Description = description,
                Price = price,
                ImageUrl = imageUrl,
                SellerId = sellerId
            };
            _db.Items.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }

        // 🔑 New methods to match IMarketService
        public async Task UpdateItemAsync(Item item)
        {
            _db.Items.Update(item);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item != null)
            {
                _db.Items.Remove(item);
                await _db.SaveChangesAsync();
            }
        }

        public async Task MarkAsSoldAsync(int id)
        {
            var item = await _db.Items.FindAsync(id);
            if (item != null)
            {
                item.IsSold = true;
                await _db.SaveChangesAsync();
            }
        }

        // ---------------- Transaction Flow ----------------

        public async Task<Transaction?> MarkInterestAsync(int itemId, int buyerId)
        {
            var item = await _db.Items.Include(i => i.Seller).FirstOrDefaultAsync(i => i.Id == itemId);
            var buyer = await _db.Users.FirstOrDefaultAsync(u => u.Id == buyerId);
            if (item == null || buyer == null) return null;

            var tx = new Transaction
            {
                ItemId = item.Id,
                BuyerId = buyerId,
                SellerId = item.SellerId,
                Status = TransactionStatus.Interested
            };
            _db.Transactions.Add(tx);
            await _db.SaveChangesAsync();

            await CreateNotificationAsync(
                item.SellerId,
                "New Buyer Interest",
                $"{buyer.DisplayName} showed interest in your item: {item.Title}",
                NotificationType.SellerActionRequired,
                1,
                tx.Id
            );

            return tx;
        }

        public async Task<Transaction?> SellerRespondAsync(int transactionId, int sellerId, bool isAvailable)
        {
            var tx = await _db.Transactions
                .Include(t => t.Item)
                .Include(t => t.Seller)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (tx == null || tx.SellerId != sellerId) return null;

            tx.Status = isAvailable ? TransactionStatus.SellerRespondedYes : TransactionStatus.SellerRespondedNo;
            tx.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            if (isAvailable)
            {
                await CreateNotificationAsync(
                    tx.BuyerId,
                    "Seller Response",
                    $"{tx.Seller.DisplayName} confirmed availability for: {tx.Item.Title}. Please provide your address.",
                    NotificationType.BuyerActionRequired,
                    1,
                    tx.Id
                );
            }
            else
            {
                await CreateNotificationAsync(
                    tx.BuyerId,
                    "Seller Response",
                    $"{tx.Seller.DisplayName} declined availability for: {tx.Item.Title}.",
                    NotificationType.Info,
                    0,
                    tx.Id
                );
            }

            return tx;
        }

        public async Task<Transaction?> ProvideAddressAsync(int transactionId, int buyerId, string address)
        {
            var tx = await _db.Transactions
                .Include(t => t.Item)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (tx == null || tx.BuyerId != buyerId) return null;
            if (tx.Status != TransactionStatus.SellerRespondedYes) return null;

            tx.ShippingAddress = address;
            tx.Status = TransactionStatus.AddressProvided;
            tx.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await CreateNotificationAsync(
                tx.SellerId,
                "Address Provided",
                $"{tx.Buyer.DisplayName} provided a shipping address for: {tx.Item.Title}. Please accept COD.",
                NotificationType.SellerActionRequired,
                1,
                tx.Id
            );

            return tx;
        }

        public async Task<Transaction?> SellerAcceptAsync(int transactionId, int sellerId)
        {
            var tx = await _db.Transactions
                .Include(t => t.Item)
                .Include(t => t.Seller)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (tx == null || tx.SellerId != sellerId) return null;
            if (tx.Status != TransactionStatus.AddressProvided) return null;

            tx.Status = TransactionStatus.SellerAccepted;
            tx.UpdatedAt = DateTime.UtcNow;
            tx.ShipmentDate = DateTime.UtcNow.AddDays(2);
            tx.Status = TransactionStatus.ShipmentScheduled;

            await _db.SaveChangesAsync();

            await CreateNotificationAsync(
                tx.BuyerId,
                "COD Accepted",
                $"{tx.Seller.DisplayName} accepted COD for '{tx.Item.Title}'. Shipment scheduled within 2 days.",
                NotificationType.Info,
                0,
                tx.Id
            );

            return tx;
        }

        public async Task<Transaction?> BuyerCancelAsync(int transactionId, int buyerId)
        {
            var tx = await _db.Transactions
                .Include(t => t.Item)
                .Include(t => t.Buyer)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (tx == null || tx.BuyerId != buyerId) return null;

            if (tx.Status == TransactionStatus.SellerRespondedNo ||
                tx.Status == TransactionStatus.ShipmentScheduled)
                return null;

            tx.Status = TransactionStatus.Cancelled;
            tx.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await CreateNotificationAsync(
                tx.SellerId,
                "Transaction Cancelled",
                $"{tx.Buyer.DisplayName} cancelled the transaction for: {tx.Item.Title}.",
                NotificationType.Info,
                0,
                tx.Id
            );

            return tx;
        }

        // ---------------- Notifications ----------------

        public async Task<List<Notification>> GetNotificationsAsync(int userId)
            => await _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

        public async Task MarkNotificationReadAsync(int notificationId, int userId)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
            if (n == null) return;
            n.IsRead = true;
            await _db.SaveChangesAsync();
        }

        private async Task CreateNotificationAsync(
            int userId,
            string title,
            string message,
            NotificationType type,
            int priority,
            int? transactionId)
        {
            var n = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                TransactionId = transactionId,
                Type = type,
                Priority = priority,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
        }
    }
}
