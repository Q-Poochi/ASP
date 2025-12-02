using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_Cart")]
    public partial class TbCart
    {
        public TbCart()
        {
            TbCartDetails = new HashSet<TbCartDetail>();
            CreateDate = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CartID { get; set; }

        [StringLength(450)]
        public string? UserID { get; set; }

        [StringLength(100)]
        public string? SessionID { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreateDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey("UserID")]
        public virtual ApplicationUser? User { get; set; }

        // Navigation Property
        public virtual ICollection<TbCartDetail> TbCartDetails { get; set; }

        // Các thuộc tính không ánh xạ vào DB (NotMapped)
        [NotMapped]
        public int TotalItems => TbCartDetails?.Sum(x => x.Quantity) ?? 0;

        [NotMapped]
        public decimal TotalAmount => TbCartDetails?.Sum(x => x.TotalPrice) ?? 0;
    }
}