using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_Post")]
    public partial class TbPost
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]//so tu tang
        public int Id { get; set; }
        [Required]
        [StringLength(150)]
        public string? Title { get; set; }
        public string Alias { get; set; }
        public int? CategoryId { get; set; }
        public string? Decription { get; set; }
        public string? Detail { get; set; }
        public bool IsActive { get; set; }
        public string? Image { get; set; }
        public string? SeoTitle { get; set; }
        public string? SeoDecription { get; set; }
        public string? SeoKeyword { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? ModifierDate { get; set; }
        public string? ModifierBy { get; set; }

        public virtual TbCategory? Category { get; set; }
        
    }
}
