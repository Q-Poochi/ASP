using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_Subcribe")]

    public partial class TbSubcribe
    {
        [Key]//Khoa chinh
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]//so tu tang
        public int Id { get; set; }
        public string? Email { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
