using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("Tb_Category")]
    public partial class TbCategory
    {
        public TbCategory()
        {
            TbNews = new HashSet<TbNews>();
            TbPosts = new HashSet<TbPost>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(150)]
        public string? Title { get; set; }
        public string? Alias { get; set; }
        //[StringLength(150)]
        //public string? TypeCode { get; set; }
        //public string? Link { get; set; }
        public string? Description { get; set; }
        [StringLength(150)]
        public string? SeoTitle { get; set; }
        [StringLength(250)]
        public string? SeoDecription { get; set; }
        [StringLength(150)]
        public string? SeoKeyword { get; set; }
        public int? Position { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifierDate { get; set; }
        public string? ModifierBy { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<TbNews> TbNews { get; set; }
        public virtual ICollection<TbPost> TbPosts { get; set; }

       
    }
}