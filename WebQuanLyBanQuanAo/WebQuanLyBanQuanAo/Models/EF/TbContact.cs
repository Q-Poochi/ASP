using Humanizer.Localisation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("Tb_Contact")]
    public partial class TbContact
    {
        public TbContact()
        {
            TbOrders = new HashSet<TbOrder>();
        }
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]//so tu tang

        public int Id { get; set; }
       [Required(ErrorMessage = "Ten khong duoc de trong")]
        [StringLength(100, ErrorMessage ="Khong duoc vuot qua 100 ky tu")]
        public string? Name { get; set; }
        [StringLength(100, ErrorMessage = "Khong duoc vuot qua 100 ky tu")]
        public string? Website { get; set; }
        [StringLength(100, ErrorMessage = "Khong duoc vuot qua 100 ky tu")]
        public string? Email { get; set; }
       
        public string? Message { get; set; }
        [StringLength(4000)]
        public DateTime? CreateDate { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? ModifierDate { get; set; }
        public string? ModifierBy { get; set; }

        public virtual ICollection<TbOrder> TbOrders { get; set; }
    }
}
