using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_CartDetail")]
    public partial class TbCartDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CartDetailID { get; set; }

        [Required]
        public int CartID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int DetailProductID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CartID")]
        public virtual TbCart? Cart { get; set; }

        [ForeignKey("ProductID")]
        public virtual TbProduct? Product { get; set; }

        [ForeignKey("DetailProductID")]
        public virtual TbDetailProduct? DetailProduct { get; set; }

        // Calculated property
        [NotMapped]
        public decimal TotalPrice => Price * Quantity;

        // Helper để lấy thông tin hiển thị
        [NotMapped]
        public string DisplayInfo
        {
            get
            {
                var info = Product?.Title ?? "Sản phẩm";
                if (DetailProduct != null)
                {
                    var variants = new List<string>();
                    if (DetailProduct.Color != null)
                        variants.Add($"Màu: {DetailProduct.Color.ColorName}");
                    if (DetailProduct.Size != null)
                        variants.Add($"Size: {DetailProduct.Size.SizeName}");
                    if (variants.Any())
                        info += $" ({string.Join(", ", variants)})";
                }
                return info;
            }
        }

    
        /// ✅ Lấy URL ảnh của variant (theo màu sắc)
         
        [NotMapped]
        public string ImageUrl
        {
            get
            {
                // ✅ 1. Ưu tiên: Ảnh của DetailProduct (theo màu)
                if (DetailProduct?.ProductImages != null && DetailProduct.ProductImages.Any())
                {
                    // Lọc ảnh thuộc DetailProductID này (quan trọng nếu có nhiều variants)
                    var variantImages = DetailProduct.ProductImages
                        .Where(img => !string.IsNullOrEmpty(img.Image))
                        .ToList();

                    if (variantImages.Any())
                    {
                        // Ưu tiên ảnh default
                        var defaultImage = variantImages.FirstOrDefault(x => x.IsDefault);
                        if (defaultImage != null)
                            return defaultImage.Image;

                        // Nếu không có ảnh default, lấy ảnh đầu tiên
                        var firstImage = variantImages.OrderBy(x => x.SortOrder).FirstOrDefault();
                        if (firstImage != null)
                            return firstImage.Image;
                    }
                }

                // ✅ 2. Fallback: Ảnh chính của sản phẩm
                if (!string.IsNullOrEmpty(Product?.Image))
                    return Product.Image;

                // ✅ 3. Ảnh mặc định
                return "/images/no-image.png";
            }
        }

        /// <summary>
        /// ✅ Lấy tên màu (để hiển thị trong giỏ hàng)
         
        [NotMapped]
        public string ColorName => DetailProduct?.Color?.ColorName ?? "";

        /// <summary>
        /// ✅ Lấy mã màu (để hiển thị color dot)
         
        [NotMapped]
        public string ColorCode => DetailProduct?.Color?.ColorCode ?? "#ffffff";

        /// <summary>
        /// ✅ Lấy tên size
         
        [NotMapped]
        public string SizeName => DetailProduct?.Size?.SizeName ?? "";

        /// <summary>
        /// ✅ Kiểm tra còn hàng không
         
        [NotMapped]
        public bool IsInStock => DetailProduct?.Quantity > 0;

        /// <summary>
        /// ✅ Số lượng tồn kho hiện tại
         
        [NotMapped]
        public int StockQuantity => DetailProduct?.Quantity ?? 0;
    }
}