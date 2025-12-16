using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("Tb_Product")]
    public partial class TbProduct
    {
        public TbProduct()
        {
            TbOrderDetails = new HashSet<TbOrderDetail>();
            TbDetailProducts = new HashSet<TbDetailProduct>();
            TbProductImages = new HashSet<TbProductImage>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("productCode")]
        [StringLength(50)]
        public string? ProductCode { get; set; }

        [Column("isHome")]
        public bool IsHome { get; set; }

        [Column("isFeature")]
        public bool IsFeature { get; set; }

        [Column("isSale")]
        public bool IsSale { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(500, ErrorMessage = "Tên sản phẩm không được quá 500 ký tự")]
        public string Title { get; set; }

        [StringLength(250)]
        public string? Alias { get; set; }

        [Column("CategoryProductID")]
        public int? CategoryProductId { get; set; }

        [Column("Description")]
        [StringLength(4000)]
        public string? Description { get; set; }

        public string? Detail { get; set; }

        [StringLength(500)]
        public string? Image { get; set; }

        // ========== GIÁ - BỎ REQUIRED (Giá sẽ tính từ biến thể) ==========
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } = 0; // Mặc định = 0

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PriceSale { get; set; }

        // ========== SỐ LƯỢNG (Tính từ DetailProduct) ==========
        [NotMapped]
        public int TotalQuantity => TbDetailProducts?.Sum(x => x.Quantity) ?? 0;

        // ========== GIÁ THỰC TẾ (Tính từ biến thể) ==========
        [NotMapped]
        public decimal LowestPrice
        {
            get
            {
                if (TbDetailProducts == null || !TbDetailProducts.Any())
                    return Price; // Giá mặc định của sản phẩm

                // Lấy FinalPrice (giá cuối cùng sau khuyến mãi) thấp nhất từ các biến thể
                var minFinalPrice = TbDetailProducts
                    .Select(x => x.FinalPrice) // FinalPrice là thuộc tính đã được tính toán trong TbDetailProduct
                    .DefaultIfEmpty(Price) // Nếu không có biến thể, lấy giá mặc định của sản phẩm
                    .Min();

                return minFinalPrice;
            }
        }

        [StringLength(250)]
        public string? SeoTitle { get; set; }

        [Column("SeoDescription")]
        [StringLength(400)]
        public string? SeoDescription { get; set; }

        [StringLength(400)]
        public string? SeoKeyword { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; }

        [StringLength(150)]
        public string? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifierDate { get; set; }

        public bool IsActive { get; set; }

        public double AverageRating { get; set; } = 0; 
        public int TotalReviews { get; set; } = 0;

        [StringLength(150)]
        public string? ModifierBy { get; set; }

        [ForeignKey("CategoryProductId")]
        public virtual TbProductCategory? CategoryProduct { get; set; }

        public virtual ICollection<TbOrderDetail> TbOrderDetails { get; set; }
        public virtual ICollection<TbDetailProduct> TbDetailProducts { get; set; }
        public virtual ICollection<TbProductImage> TbProductImages { get; set; }
    }
}