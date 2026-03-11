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
        [Column("isNew")]
        public bool IsNew { get; set; }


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

        // ========== CỘT LƯU TRỮ TRONG DB (Để Filter/Sort hoạt động) ==========
        // Giá gốc thấp nhất của các biến thể
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } = 0;

        // Giá khuyến mãi thấp nhất (nếu có)
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PriceSale { get; set; }

        // ========== THUỘC TÍNH ẢO (Chỉ dùng để hiển thị trên View) ==========

        [NotMapped]
        public int TotalQuantity
        {
            get
            {
                // Tính tổng số lượng từ các biến thể
                return TbDetailProducts != null ? TbDetailProducts.Sum(x => x.Quantity) : 0;
            }
        }

        // Logic hiển thị giá thông minh trên View
        [NotMapped]
        public decimal DisplayPrice
        {
            get
            {
                // Nếu có giá Sale và giá Sale nhỏ hơn giá gốc -> Hiển thị giá Sale
                if (PriceSale.HasValue && PriceSale.Value > 0 && PriceSale.Value < Price)
                {
                    return PriceSale.Value;
                }
                return Price;
            }
        }

        // Kiểm tra xem có đang giảm giá không
        [NotMapped]
        public bool HasDiscount
        {
            get
            {
                return PriceSale.HasValue && PriceSale.Value < Price;
            }
        }

        // ... (Các thuộc tính SEO và Audit giữ nguyên) ...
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