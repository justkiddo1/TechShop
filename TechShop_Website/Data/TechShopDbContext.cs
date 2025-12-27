using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Data
{
    public class TechShopDbContext : DbContext
    {
        public TechShopDbContext() : base("name=TechShopDbContext")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<TechShopDbContext>()); 
            this.Configuration.ProxyCreationEnabled = false;
            this.Configuration.LazyLoadingEnabled = false;
        }

        // DbSets
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ReviewProduct> ReviewProducts { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // User-Role
            modelBuilder.Entity<User>()
                .HasRequired(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            // Cart
            modelBuilder.Entity<Cart>()
                .HasRequired(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.User_id);

            modelBuilder.Entity<Cart>()
                .HasRequired(c => c.Product)
                .WithMany(p => p.Carts)
                .HasForeignKey(c => c.Product_id)
                .WillCascadeOnDelete(false);

            // Order
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Payment)
                .WithMany()
                .HasForeignKey(o => o.PaymentId)
                .WillCascadeOnDelete(false);

            // Order → Product (fix cascade)
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId)
                .WillCascadeOnDelete(false);

            // OrderDetail
            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId);

            modelBuilder.Entity<OrderDetail>()
                .HasRequired(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .WillCascadeOnDelete(false);

            // ReviewProduct
            modelBuilder.Entity<ReviewProduct>()
                .HasRequired(r => r.User)
                .WithMany(u => u.ReviewProducts)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<ReviewProduct>()
                .HasRequired(r => r.Product)
                .WithMany(p => p.ReviewProducts)
                .HasForeignKey(r => r.ProductId);

            // Product
            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Product>()
                .HasOptional(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId);

            // Precision cho tiền tệ
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MinimumOrderAmount)
                .HasPrecision(18, 2);

            // User string length
            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.UserName)
                .HasMaxLength(50);

            base.OnModelCreating(modelBuilder);
        }
    }
}
