using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_ColorManage")]
    public partial class TbColorManage
    {
        public TbColorManage()
        {
            TbDetailProducts = new HashSet<TbDetailProduct>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ColorID { get; set; }

        [Required(ErrorMessage = "Tên màu không được để trống")]
        [StringLength(100)]
        public string ColorName { get; set; } = string.Empty; // Sửa CS8618

        [StringLength(50)]
        public string? ColorCode { get; set; }

        public bool IsActive { get; set; } = true;
        public int? SortOrder { get; set; }

        public virtual ICollection<TbDetailProduct> TbDetailProducts { get; set; } = new HashSet<TbDetailProduct>(); // Sửa CS8618
    }
}