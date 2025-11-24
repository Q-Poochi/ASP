using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_ProductCategory")]
    public partial class TbProductCategory
    {
        public TbProductCategory()
        {
            TbProducts = new HashSet<TbProduct>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(150)]
        public string Title { get; set; }

        [StringLength(250)]
        public string? Alias { get; set; }

        [StringLength(4000)]
        public string? Description { get; set; }

        [StringLength(250)]
        public string? Icon { get; set; }

        [StringLength(250)]
        public string? SeoTitle { get; set; }

        [StringLength(500)]
        public string? SeoDescription { get; set; }

        [StringLength(250)]
        public string? SeoKeyword { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateDate { get; set; }

        [StringLength(150)]
        public string? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifierDate { get; set; }

        [StringLength(150)]
        public string? ModifierBy { get; set; }

        public string? Image { get; set; }

        public bool IsActive { get; set; }
        public int Position { get; set; }

        public virtual ICollection<TbProduct> TbProducts { get; set; }
        // ===========================================
    }
}