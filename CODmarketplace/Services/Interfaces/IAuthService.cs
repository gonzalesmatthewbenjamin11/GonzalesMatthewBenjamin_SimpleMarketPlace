// Services/Interfaces/IAuthService.cs
using CODmarketplace.Models;

namespace CODmarketplace.Services.Interfaces
{
    // Handles registration and login validation
    public interface IAuthService
    {
        Task<User?> RegisterAsync(string email, string password, string displayName);
        Task<User?> ValidateLoginAsync(string email, string password);
        string HashPassword(string raw);
    }
}
