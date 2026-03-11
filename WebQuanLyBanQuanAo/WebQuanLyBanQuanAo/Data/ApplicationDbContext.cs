using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using WebQuanLyBanQuanAo.Models;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ================== DB SETS ==================
        public DbSet<TbNews> TbNews { get; set; }
        public DbSet<TbCategory> TbCategories { get; set; }
        public DbSet<TbPost> TbPosts { get; set; }
        public DbSet<TbProduct> TbProducts { get; set; }
        public DbSet<TbProductCategory> TbProductCategories { get; set; }

        public DbSet<TbColorManage> TbColorManages { get; set; }
        public DbSet<TbSizeManage> TbSizeManages { get; set; }
        public DbSet<TbDetailProduct> TbDetailProducts { get; set; }
        public DbSet<TbProductImage> TbProductImages { get; set; }

        public DbSet<TbContact> TbContacts { get; set; }
        public DbSet<TbQuangCao> TbQuangCaos { get; set; }
        public DbSet<TbSubcribe> TbSubcribes { get; set; }
        public DbSet<TbSystemSetting> TbSystemSettings { get; set; }
        public DbSet<TbUserWishlist> TbUserWishlists { get; set; }

        // Views
        public DbSet<VwOrderSummary> VwOrderSummaries { get; set; }

        // Cart & Orders
        public DbSet<TbCart> TbCarts { get; set; }
        public DbSet<TbCartDetail> TbCartDetails { get; set; }
        public DbSet<TbOrder> TbOrders { get; set; }
        public DbSet<TbOrderDetail> TbOrderDetails { get; set; }

        // Marketing & Reviews
        public DbSet<TbDiscount> TbDiscounts { get; set; }
        public DbSet<TbProductReview> TbProductReviews { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================== 1. CONFIGURATION FOR ORDERS (Thay thế cho code Migration cũ) ==================
            modelBuilder.Entity<TbOrder>(entity =>
            {
                entity.ToTable("tb_Order"); // Đặt tên bảng rõ ràng
                entity.HasKey(e => e.OrderID);

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.ShippingFee).HasColumnType("decimal(18, 2)").HasDefaultValue(0);
                entity.Property(e => e.Discount).HasColumnType("decimal(18, 2)").HasDefaultValue(0);
                entity.Property(e => e.FinalAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OrderCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CustomerPhone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CustomerEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ShippingAddress).IsRequired().HasMaxLength(500);

                // Config default values cho Status
                entity.Property(e => e.OrderStatus).HasMaxLength(50).HasDefaultValue("Pending");
                entity.Property(e => e.PaymentStatus).HasMaxLength(50).HasDefaultValue("Pending");
            });

            modelBuilder.Entity<TbOrderDetail>(entity =>
            {
                entity.ToTable("tb_OrderDetail");
                entity.HasKey(e => e.OrderDetailID);

                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Discount).HasColumnType("decimal(18, 2)").HasDefaultValue(0);
                entity.Property(e => e.ProductName).HasMaxLength(200).IsRequired();

                // Relationship: Order -> OrderDetail
                entity.HasOne(d => d.Order)
                      .WithMany(p => p.TbOrderDetails)
                      .HasForeignKey(d => d.OrderID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ================== 2. SEED DATA (Admin & Roles) ==================
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "role-admin", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "role-user", Name = "User", NormalizedName = "USER" }
            );

            modelBuilder.Entity<ApplicationUser>().HasData(
               new ApplicationUser
               {
                   Id = "admin-001",
                   UserName = "admin@shop.com",
                   NormalizedUserName = "ADMIN@SHOP.COM",
                   Email = "admin@shop.com",
                   NormalizedEmail = "ADMIN@SHOP.COM",
                   EmailConfirmed = true,
                   PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Admin@123"),
                   SecurityStamp = Guid.NewGuid().ToString(),
                   FullName = "Administrator",
                   IsActive = true,
                   CreatedDate = DateTime.Now
               }
            );

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
               new IdentityUserRole<string> { UserId = "admin-001", RoleId = "role-admin" }
            );

            // ================== 3. OTHER CONFIGURATIONS ==================

            // Discount Decimal Config
            modelBuilder.Entity<TbDiscount>(entity =>
            {
                entity.Property(e => e.Value).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MinOrderAmount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(18, 2)");
            });

            // Product Review Relationships
            modelBuilder.Entity<TbProductReview>(entity =>
            {
                entity.HasOne(r => r.Product).WithMany().HasForeignKey(r => r.ProductID).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserID).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(r => r.Order).WithMany().HasForeignKey(r => r.OrderID).OnDelete(DeleteBehavior.SetNull);
            });

            // Cart Relationships & Constraints
            modelBuilder.Entity<TbCart>(entity =>
            {
                entity.HasOne(c => c.User).WithMany(u => u.TbCarts).HasForeignKey(c => c.UserID).OnDelete(DeleteBehavior.SetNull);
                // Unique constraint: 1 User only has 1 Active Cart
                entity.HasIndex(c => new { c.UserID, c.IsActive })
                      .IsUnique()
                      .HasFilter("[UserID] IS NOT NULL AND [IsActive] = 1")
                      .HasDatabaseName("IX_TbCart_UserID_IsActive_Unique");
            });

            modelBuilder.Entity<TbCartDetail>(entity =>
            {
                entity.HasOne(cd => cd.Cart).WithMany(c => c.TbCartDetails).HasForeignKey(cd => cd.CartID).OnDelete(DeleteBehavior.Cascade);

                // NoAction để tránh lỗi Circular Cascade Path của SQL Server
                entity.HasOne(cd => cd.DetailProduct).WithMany().HasForeignKey(cd => cd.DetailProductID).HasPrincipalKey(dp => dp.Id).OnDelete(DeleteBehavior.NoAction);
            });

            // Detail Product Relationships
            modelBuilder.Entity<TbDetailProduct>(entity =>
            {
                entity.HasOne(d => d.Product).WithMany(p => p.TbDetailProducts).HasForeignKey(d => d.ProductID).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(d => d.Size).WithMany(s => s.TbDetailProducts).HasForeignKey(d => d.SizeID).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.Color).WithMany(c => c.TbDetailProducts).HasForeignKey(d => d.ColorID).OnDelete(DeleteBehavior.SetNull);
                // Unique Variant
                entity.HasIndex(d => new { d.ProductID, d.SizeID, d.ColorID }).IsUnique();
            });

            // Product Image
            modelBuilder.Entity<TbProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.TbProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // View Configuration (Fix lỗi warning decimal cho view)
            modelBuilder.Entity<VwOrderSummary>(entity =>
            {
                entity.HasNoKey().ToView("VwOrderSummary");
                entity.Property(v => v.TotalAmount).HasColumnType("decimal(18, 2)");
            });
        }
    }
}