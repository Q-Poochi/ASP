using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_DetailProduct")]
    public partial class TbDetailProduct
    {
        public TbDetailProduct()
        {
            ProductImages = new HashSet<TbProductImage>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        public int ProductID { get; set; }

        public int? SizeID { get; set; }

        public bool IsActive { get; set; } = true;

        public int? ColorID { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        // ========== GIÁ GỐC ==========
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PriceAdjustment { get; set; }

        // ========== KHUYẾN MÃI ==========
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? SalePrice { get; set; }

        [Range(0, 100)]
        public int? DiscountPercent { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SaleStartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SaleEndDate { get; set; }

        /// <summary>
        /// Có đang trong thời gian khuyến mãi không?
        /// </summary>
        [NotMapped]
        public bool IsOnSale
        {
            get
            {
                if (!SalePrice.HasValue || SalePrice >= PriceAdjustment)
                    return false;

                var now = DateTime.Now;

                if (SaleStartDate.HasValue && SaleEndDate.HasValue)
                {
                    return now >= SaleStartDate && now <= SaleEndDate;
                }

                if (SaleStartDate.HasValue)
                {
                    return now >= SaleStartDate;
                }

                if (SaleEndDate.HasValue)
                {
                    return now <= SaleEndDate;
                }

                return true;
            }
        }

        /// <summary>
        /// Giá cuối cùng khách hàng phải trả
        /// </summary>
        [NotMapped]
        public decimal FinalPrice
        {
            get
            {
                if (IsOnSale && SalePrice.HasValue)
                {
                    return SalePrice.Value;
                }
                return PriceAdjustment ?? 0;
            }
        }

        /// <summary>
        /// Số tiền tiết kiệm được
        /// </summary>
        [NotMapped]
        public decimal SavedAmount
        {
            get
            {
                if (IsOnSale && PriceAdjustment.HasValue && SalePrice.HasValue)
                {
                    return PriceAdjustment.Value - SalePrice.Value;
                }
                return 0;
            }
        }

        [StringLength(100)]
        public string? SKU { get; set; }

        // ========== ẢNH CỦA BIẾN THỂ ==========
        /// <summary>
        /// Danh sách ảnh của biến thể này (theo màu sắc)
        /// </summary>
        public virtual ICollection<TbProductImage> ProductImages { get; set; }

        /// <summary>
        /// Ảnh đại diện của biến thể (ảnh đầu tiên hoặc ảnh default)
        /// </summary>
        [NotMapped]
        public string? MainImage
        {
            get
            {
                if (ProductImages == null || !ProductImages.Any())
                    return Product?.Image; // Fallback về ảnh chính của sản phẩm

                // Ưu tiên ảnh default
                var defaultImage = ProductImages.FirstOrDefault(x => x.IsDefault);
                if (defaultImage != null)
                    return defaultImage.Image;

                // Nếu không có, lấy ảnh đầu tiên
                return ProductImages.OrderBy(x => x.SortOrder).FirstOrDefault()?.Image;
            }
        }

        [ForeignKey("ProductID")]
        public virtual TbProduct? Product { get; set; }

        [ForeignKey("SizeID")]
        public virtual TbSizeManage? Size { get; set; }

        [ForeignKey("ColorID")]
        public virtual TbColorManage? Color { get; set; }
    }
}