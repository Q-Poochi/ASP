using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQuanLyBanQuanAo.Models.EF
{
    // Models/EF/TbDiscount.cs
    [Table("tb_Discount")]
    public class TbDiscount
    {
        [Key]
        public int DiscountID { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        public int Type { get; set; } // 1=%, 2=Fixed

        public decimal Value { get; set; }

        public decimal? MinOrderAmount { get; set; }

        public decimal? MaxDiscountAmount { get; set; }

        public int? UsageLimit { get; set; }

        public int UsedCount { get; set; } = 0;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}