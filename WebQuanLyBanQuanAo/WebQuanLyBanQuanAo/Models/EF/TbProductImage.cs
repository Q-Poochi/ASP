using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_ProductImage")]
    public partial class TbProductImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// ID sản phẩm chính (giữ lại để tương thích)
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// ID biến thể (Size + Màu cụ thể)
        /// NULL = ảnh chung của sản phẩm
        /// Có giá trị = ảnh của biến thể cụ thể
        /// </summary>
        public int? DetailProductId { get; set; }

        [StringLength(500)]
        public string? Image { get; set; }

        /// <summary>
        /// Ảnh mặc định hiển thị đầu tiên
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự hiển thị
        /// </summary>
        public int? SortOrder { get; set; }

        [ForeignKey("ProductId")]
        public virtual TbProduct? Product { get; set; }

        [ForeignKey("DetailProductId")]
        public virtual TbDetailProduct? DetailProduct { get; set; }
    }
}