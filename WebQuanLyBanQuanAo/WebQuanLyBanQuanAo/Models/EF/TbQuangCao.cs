using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_QuangCao")]
    public partial class TbQuangCao
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]//so tu tang
        public int Id { get; set; }
        [Required]
        [StringLength(150)]
        public string? Title { get; set; }
        [StringLength(500)]
        public string? Decription { get; set; }
        [StringLength(500)]
        public string? Image { get; set; }
        [Required]
        [StringLength(500)]
        public int? Type { get; set; }
        public string? Link { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? ModifierDate { get; set; }
        public string? ModifierBy { get; set; }
    }
}
