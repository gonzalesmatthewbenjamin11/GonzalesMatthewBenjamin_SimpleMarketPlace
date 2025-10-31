// Services/AuthService.cs
using CODmarketplace.Data;
using CODmarketplace.Models;
using CODmarketplace.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CODmarketplace.Services
{
    // Implements simple registration and login checks
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        public AuthService(AppDbContext db) => _db = db;

        // Register a new user with Gmail-only email and min 8-char password
        public async Task<User?> RegisterAsync(string email, string password, string displayName)
        {
            // Validate email (must end with @gmail.com)
            if (string.IsNullOrWhiteSpace(email) || !email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                return null;

            // Validate password length (>= 8)
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return null;

            // Enforce unique email
            if (await _db.Users.AnyAsync(u => u.Email == email))
                return null;

            // Create and persist user
            var user = new User
            {
                Email = email,
                DisplayName = displayName,
                PasswordHash = HashPassword(password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        // Validate login via email and password hash comparison
        public async Task<User?> ValidateLoginAsync(string email, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            var hash = HashPassword(password);
            return hash == user.PasswordHash ? user : null;
        }

        // SHA256 hashing (demo). For production, use salted hashing (e.g., PBKDF2)
        public string HashPassword(string raw)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
