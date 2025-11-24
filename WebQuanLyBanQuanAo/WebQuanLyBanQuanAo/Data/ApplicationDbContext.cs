using Microsoft.EntityFrameworkCore;
using WebQuanLyBanQuanAo.Models.EF;

namespace WebQuanLyBanQuanAo.Data
{
    public class ApplicationDbContext : DbContext // Nếu dùng Identity thì kế thừa IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ========== CÁC BẢNG CHÍNH ==========
        public DbSet<TbNews> TbNews { get; set; }
        public DbSet<TbCategory> TbCategories { get; set; }
        public DbSet<TbPost> TbPosts { get; set; }
        public DbSet<TbProduct> TbProducts { get; set; }
        public DbSet<TbProductCategory> TbProductCategories { get; set; }
       
        

        // ========== CÁC BẢNG MỚI (Size, Color...) ==========
        public DbSet<TbColorManage> TbColorManages { get; set; }
        public DbSet<TbSizeManage> TbSizeManages { get; set; }
        public DbSet<TbDetailProduct> TbDetailProducts { get; set; }
        public DbSet<TbProductImage> TbProductImages { get; set; }

        // ========== CÁC BẢNG BỔ SUNG (Lấy từ WebQuanLyBanHangContext sang) ==========
        // Thêm những dòng này để không bị mất bảng khi bỏ file kia
        public DbSet<TbContact> TbContacts { get; set; }
        public DbSet<TbQuangCao> TbQuangCaos { get; set; }
        public DbSet<TbSubcribe> TbSubcribes { get; set; }
        public DbSet<TbSystemSetting> TbSystemSettings { get; set; }
        public DbSet<VwOrderSummary> VwOrderSummaries { get; set; }
        public DbSet<TbCart> TbCarts { get; set; }
        public DbSet<TbCartDetail> TbCartDetails { get; set; }
        public DbSet<TbOrder> TbOrders { get; set; }
        public DbSet<TbOrderDetail> TbOrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- GIỮ NGUYÊN CẤU HÌNH CỦA BẠN ---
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

            // Cấu hình cho View (nếu có dùng VwOrderSummary)
            modelBuilder.Entity<VwOrderSummary>().HasNoKey().ToView("VwOrderSummary");
        }

        // XÓA đoạn "public static implicit operator..." đi, nó gây lỗi logic.
    }
}