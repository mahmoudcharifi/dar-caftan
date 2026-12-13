
using DarCaftan.API.Entities.Catalog;
using DarCaftan.API.Entities.Orders;
using DarCaftan.API.Entities.CustomOrders;
using DarCaftan.API.Entities.Administration;
using Microsoft.EntityFrameworkCore;

namespace DarCaftan.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // ==============================
    // CATALOG
    // ==============================

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    // ==============================
    // ORDERS
    // ==============================

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ShippingAddress> ShippingAddresses => Set<ShippingAddress>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // ==============================
    // CUSTOM ORDERS
    // ==============================

    public DbSet<CustomOrderRequest> CustomOrderRequests => Set<CustomOrderRequest>();
    public DbSet<CustomOrderQuote> CustomOrderQuotes => Set<CustomOrderQuote>();

    // ==============================
    // ADMINISTRATION
    // ==============================

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<ShippingZone> ShippingZones => Set<ShippingZone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==============================
        // CATEGORIES
        // ==============================

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Slug).IsUnique();

            entity.Property(c => c.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(c => c.Slug)
                .HasMaxLength(180)
                .IsRequired();
        });

        // ==============================
        // PRODUCTS
        // ==============================

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(p => p.Slug).IsUnique();
            entity.HasIndex(p => p.Reference).IsUnique();

            entity.Property(p => p.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(p => p.Slug)
                .HasMaxLength(220)
                .IsRequired();

            entity.Property(p => p.Reference)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Price)
                .HasPrecision(12, 2);

            entity.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==============================
        // PRODUCT IMAGES
        // ==============================

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.Property(i => i.ImageUrl)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(i => i.PublicId)
                .HasMaxLength(255);

            entity.HasOne(i => i.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ==============================
        // PRODUCT VARIANTS
        // ==============================

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasIndex(v => new
            {
                v.ProductId,
                v.Size,
                v.Color
            }).IsUnique();

            entity.HasOne(v => v.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ==============================
        // CUSTOMERS
        // ==============================

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.Phone)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(c => c.Email)
                .HasMaxLength(255);
        });

        // ==============================
        // SHIPPING ADDRESSES
        // ==============================

        modelBuilder.Entity<ShippingAddress>(entity =>
        {
            entity.Property(a => a.City)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.AddressLine)
                .HasMaxLength(500)
                .IsRequired();

            entity.HasOne(a => a.Customer)
                .WithMany()
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==============================
        // ORDERS
        // ==============================

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(o => o.OrderNumber).IsUnique();

            entity.Property(o => o.OrderNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(o => o.Subtotal)
                .HasPrecision(12, 2)
                .IsRequired();

            entity.Property(o => o.DeliveryFee)
                .HasPrecision(12, 2)
                .IsRequired(false);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(12, 2)
                .IsRequired(false);

            entity.HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==============================
        // ORDER ITEMS
        // ==============================

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(i => i.UnitPrice).HasPrecision(12, 2);
            entity.Property(i => i.TotalPrice).HasPrecision(12, 2);

            entity.HasOne(i => i.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ==============================
        // CUSTOM ORDER REQUESTS
        // ==============================

        modelBuilder.Entity<CustomOrderRequest>(entity =>
        {
            entity.HasIndex(r => r.RequestNumber).IsUnique();

            entity.Property(r => r.RequestNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(r => r.Phone)
                .HasMaxLength(20)
                .IsRequired();
        });

        // ==============================
        // CUSTOM ORDER QUOTES
        // ==============================

        modelBuilder.Entity<CustomOrderQuote>(entity =>
        {
            entity.Property(q => q.ProposedPrice)
                .HasPrecision(12, 2);

            entity.HasOne(q => q.CustomOrderRequest)
                .WithMany()
                .HasForeignKey(q => q.CustomOrderRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ==============================
        // ADMIN USERS
        // ==============================

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.HasIndex(a => a.Email).IsUnique();

            entity.Property(a => a.Email)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(a => a.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();
        });

        // ==============================
        // ORDER STATUS HISTORY
        // ==============================

        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.HasOne(h => h.Order)
                .WithMany()
                .HasForeignKey(h => h.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.AdminUser)
                .WithMany()
                .HasForeignKey(h => h.AdminUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ==============================
        // SHIPPING ZONES
        // ==============================

        modelBuilder.Entity<ShippingZone>(entity =>
        {
            entity.HasIndex(s => s.City).IsUnique();

            entity.Property(s => s.City)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(s => s.Region)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(s => s.DeliveryFee)
                .HasPrecision(12, 2);
        });
    }
}
