using Microsoft.EntityFrameworkCore;
using SV22T1020704.Shop.Data.Entities;

namespace SV22T1020704.Shop.Data
{
    /// <summary>
    /// DbContext tích hợp các Entity e-commerce.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // === DbSets ===
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductPhoto> ProductPhotos { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // base.OnModelCreating(builder);

            // ===== Category → Product (1:N) =====
            builder.Entity<Product>(entity =>
            {
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(p => p.CategoryId);
                entity.HasIndex(p => p.ProductName);
            });

            // ===== Product → ProductPhoto (1:N) =====
            builder.Entity<ProductPhoto>(entity =>
            {
                entity.HasOne(pp => pp.Product)
                      .WithMany(p => p.Photos)
                      .HasForeignKey(pp => pp.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Product → ProductAttribute (1:N) =====
            builder.Entity<ProductAttribute>(entity =>
            {
                entity.HasOne(pa => pa.Product)
                      .WithMany(p => p.Attributes)
                      .HasForeignKey(pa => pa.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Order → OrderDetail (1:N) =====
            builder.Entity<OrderDetail>(entity =>
            {
                // Khóa chính kết hợp (Composite Key)
                entity.HasKey(od => new { od.OrderId, od.ProductId });

                entity.HasOne(od => od.Order)
                      .WithMany(o => o.OrderDetails)
                      .HasForeignKey(od => od.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(od => od.Product)
                      .WithMany(p => p.OrderDetails)
                      .HasForeignKey(od => od.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Order Indexes =====
            builder.Entity<Order>(entity =>
            {
                entity.HasIndex(o => o.UserId);
                entity.HasIndex(o => o.OrderDate);
            });

        }
    }
}
