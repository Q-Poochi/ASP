using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public int DetailProductID { get; set; } // Variant (Size + Color)

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } // Giá tại thời điểm thêm vào giỏ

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

        // Lấy URL ảnh
        [NotMapped]
        public string ImageUrl
        {
            get
            {
                // Ưu tiên ảnh từ DetailProduct
                if (DetailProduct?.ProductImages != null && DetailProduct.ProductImages.Any())
                {
                    var firstImage = DetailProduct.ProductImages
                        .OrderBy(x => x.IsDefault ? 0 : 1)
                        .ThenBy(x => x.SortOrder)
                        .FirstOrDefault();

                    if (!string.IsNullOrEmpty(firstImage?.Image))
                        return firstImage.Image;
                }

                // Fallback về ảnh sản phẩm chính
                if (!string.IsNullOrEmpty(Product?.Image))
                    return Product.Image;

                // Ảnh mặc định
                return "/images/no-image.png";
            }
        }
    }
}