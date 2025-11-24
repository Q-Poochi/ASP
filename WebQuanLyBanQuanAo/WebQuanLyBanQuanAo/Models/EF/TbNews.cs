using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_News")]
    public partial class TbNews
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Bạn không được để trống tiêu đề tin")]
        [StringLength(150)]
        public string? Title { get; set; }

       
        [StringLength(150)]
        public string Alias { get; set; }

        public int? CategoryId { get; set; }

        public string? Description { get; set; } 

        public string? Detail { get; set; }
        public string? Image { get; set; }

        [StringLength(250)]
        public string? SeoTitle { get; set; }

        [StringLength(500)]
        public string? SeoDescription { get; set; }

        [StringLength(250)]
        public string? SeoKeyword { get; set; }
        public bool  IsActive { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? ModifierDate { get; set; }
        public string? ModifierBy { get; set; }

        [ForeignKey("CategoryId")]
        public virtual TbCategory? Category { get; set; }
    }
}
