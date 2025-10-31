using CODmarketplace.Models;

namespace CODmarketplace.Services.Interfaces
{
    // Separation if you want standalone notification features
    public interface INotificationService
    {
        Task<List<Notification>> ListAsync(int userId);
        Task MarkReadAsync(int id, int userId);

        // 🔑 New methods
        Task RemoveAsync(int id, int userId);
        Task ClearAllAsync(int userId);
    }
}
