using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_OrderDetail")]
    public partial class TbOrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailID { get; set; }

        [Required]
        public int OrderID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int DetailProductID { get; set; } // Variant

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } // Snapshot tên sản phẩm

        [StringLength(50)]
        public string? SizeName { get; set; }

        [StringLength(50)]
        public string? ColorName { get; set; }

        [StringLength(500)]
        public string? ProductImage { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; } // Giá tại thời điểm đặt hàng

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Discount { get; set; } = 0;

        // Navigation
        [ForeignKey("OrderID")]
        public virtual TbOrder? Order { get; set; }

        [ForeignKey("ProductID")]
        public virtual TbProduct? Product { get; set; }

        [ForeignKey("DetailProductID")]
        public virtual TbDetailProduct? DetailProduct { get; set; }

        // Calculated
        [NotMapped]
        public decimal TotalPrice => (Price - Discount) * Quantity;
    }
}