using Microsoft.EntityFrameworkCore;
using OnlineMart.Models;

namespace OnlineMart.Data
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<OnlineMart.Models.User> Users { get; set; }
        public DbSet<OnlineMart.Models.Product> Products { get; set; }
        public DbSet<OnlineMart.Models.Category> Categories { get; set; }

        public DbSet<OnlineMart.Models.CartItem> CartItems { get; set; }

         public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseItem> PurchaseItems { get; set; }
    }
}
