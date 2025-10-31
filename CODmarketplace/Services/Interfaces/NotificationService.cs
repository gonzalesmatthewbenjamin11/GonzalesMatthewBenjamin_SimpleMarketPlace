using CODmarketplace.Data;
using CODmarketplace.Models;
using CODmarketplace.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CODmarketplace.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _db;
        public NotificationService(AppDbContext db) => _db = db;

        // List notifications for a user, including related Transaction + Item
        public async Task<List<Notification>> ListAsync(int userId)
            => await _db.Notifications
                .Where(n => n.UserId == userId)
                .Include(n => n.Transaction)
                    .ThenInclude(t => t.Item)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

        // Mark a notification as read
        public async Task MarkReadAsync(int id, int userId)
        {
            var n = await _db.Notifications
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (n == null) return;

            n.IsRead = true;
            await _db.SaveChangesAsync();
        }

        // Remove a single notification
        public async Task RemoveAsync(int id, int userId)
        {
            var notif = await _db.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (notif != null)
            {
                _db.Notifications.Remove(notif);
                await _db.SaveChangesAsync();
            }
        }

        // Clear all notifications for a user
        public async Task ClearAllAsync(int userId)
        {
            var notifs = _db.Notifications.Where(n => n.UserId == userId);
            _db.Notifications.RemoveRange(notifs);
            await _db.SaveChangesAsync();
        }
    }
}
