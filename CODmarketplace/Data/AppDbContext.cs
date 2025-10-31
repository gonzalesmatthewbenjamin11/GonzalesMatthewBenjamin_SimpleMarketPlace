// Data/AppDbContext.cs
using CODmarketplace.Models;
using Microsoft.EntityFrameworkCore;

namespace CODmarketplace.Data
{
    // EF Core DbContext to manage your entities/tables
    public class AppDbContext : DbContext
    {
        // Constructor accepts options from DI
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tables
        public DbSet<User> Users => Set<User>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique index on email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // 🔑 Configure Transaction relationships to avoid multiple cascade paths
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Buyer)
                .WithMany()
                .HasForeignKey(t => t.BuyerId)
                .OnDelete(DeleteBehavior.Restrict); // no cascade delete

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Seller)
                .WithMany()
                .HasForeignKey(t => t.SellerId)
                .OnDelete(DeleteBehavior.Restrict); // no cascade delete

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Item)
                .WithMany()
                .HasForeignKey(t => t.ItemId)
                .OnDelete(DeleteBehavior.Cascade); // safe to cascade here

            // ✅ Explicit precision for decimal Price to avoid warnings
            modelBuilder.Entity<Item>()
                .Property(i => i.Price)
                .HasPrecision(18, 2);

            // Seed two demo accounts (passwords will be hashed)
            var sellerId = 1;
            var buyerId = 2;

            var sellerHash = SimpleHash("SellerPass1"); // >= 8 chars
            var buyerHash = SimpleHash("BuyerPass1");   // >= 8 chars

            modelBuilder.Entity<User>().HasData(
                new User { Id = sellerId, Email = "seller.demo@gmail.com", DisplayName = "Demo Seller", PasswordHash = sellerHash },
                new User { Id = buyerId, Email = "buyer.demo@gmail.com", DisplayName = "Demo Buyer", PasswordHash = buyerHash }
            );

            // Seed two items for the seller
            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Title = "Vintage Camera", Description = "Clean lens, great condition.", Price = 3500, ImageUrl = "https://picsum.photos/seed/camera/500/300", SellerId = sellerId },
                new Item { Id = 2, Title = "Gaming Mouse", Description = "RGB, 6 buttons, lightly used.", Price = 1200, ImageUrl = "https://picsum.photos/seed/mouse/500/300", SellerId = sellerId }
            );
        }

        // Simple SHA256 hash helper used only during seeding
        private static string SimpleHash(string input)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(input);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
