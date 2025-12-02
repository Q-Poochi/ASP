using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Models;
using WebQuanLyBanQuanAo.Models.EF;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System; // Cần thêm System cho DateTime.Now

namespace WebQuanLyBanQuanAo.Data
{
   
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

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
        public DbSet<VwOrderSummary> VwOrderSummaries { get; set; }
        public DbSet<TbCart> TbCarts { get; set; }
        public DbSet<TbCartDetail> TbCartDetails { get; set; }
        public DbSet<TbOrder> TbOrders { get; set; }
        public DbSet<TbOrderDetail> TbOrderDetails { get; set; }
        public DbSet<TbDiscount> TbDiscounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);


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

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "role-admin",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "role-user",
                    Name = "User",
                    NormalizedName = "USER"
                }
            );

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
               new IdentityUserRole<string>
               {
                   UserId = "admin-001",
                   RoleId = "role-admin"
               }
           );
           
           // Các cấu hình DbContext tùy chỉnh của bạn (vẫn giữ nguyên)
            modelBuilder.Entity<TbDiscount>(entity =>
            {
                entity.Property(e => e.Value).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MinOrderAmount).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(18, 2)");
            });

          

            modelBuilder.Entity<TbDetailProduct>()
                .HasOne(d => d.Product)
                .WithMany(p => p.TbDetailProducts)
                .HasForeignKey(d => d.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TbDetailProduct>()
                .HasOne(d => d.Size)
                .WithMany(s => s.TbDetailProducts)
                .HasForeignKey(d => d.SizeID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TbDetailProduct>()
                .HasOne(d => d.Color)
                .WithMany(c => c.TbDetailProducts)
                .HasForeignKey(d => d.ColorID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TbProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.TbProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TbDetailProduct>()
                .HasIndex(d => new { d.ProductID, d.SizeID, d.ColorID })
                .IsUnique();
            
            
            modelBuilder.Entity<VwOrderSummary>().HasNoKey().ToView("VwOrderSummary");
        }
    }
}