using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_ProductImage")]
    public class TbProductImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // ✅ QUAN TRỌNG: Liên kết với DetailProduct (không phải Product)
      
        public int? DetailProductId { get; set; }

        // ✅ Giữ ProductId để dễ query (optional)
        public int? ProductId { get; set; }

        [Required]
        [StringLength(500)]
        public string Image { get; set; } = string.Empty;

        public bool IsDefault { get; set; }

        public int SortOrder { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; }

        // ✅ Navigation Properties
        [ForeignKey("DetailProductId")]
        public virtual TbDetailProduct? DetailProduct { get; set; }

        [ForeignKey("ProductId")]
        public virtual TbProduct? Product { get; set; }
    }
}