using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_SizeManage")]
    public partial class TbSizeManage
    {
        public TbSizeManage()
        {
            TbDetailProducts = new HashSet<TbDetailProduct>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SizeID { get; set; }

        [Required(ErrorMessage = "Tên size không được để trống")]
        [StringLength(50)]
        public string SizeName { get; set; } = string.Empty; // Sửa CS8618

        [StringLength(255)]
        public string? Description { get; set; }

        public int? SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<TbDetailProduct> TbDetailProducts { get; set; } = new HashSet<TbDetailProduct>(); // Sửa CS8618
    }
}