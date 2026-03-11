using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebQuanLyBanQuanAo.Models.EF
{
    [Table("tb_Order")]
    public partial class TbOrder
    {
        public TbOrder()
        {
            TbOrderDetails = new HashSet<TbOrderDetail>();
            OrderDate = DateTime.Now;
            OrderCode = GenerateOrderCode();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderID { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; } // Mã đơn hàng: ORD20241122001

        [StringLength(450)]
        public string? UserID { get; set; } // Null nếu guest

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(20)]
        public string CustomerPhone { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerEmail { get; set; }

        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; }

        [StringLength(100)]
        public string? Ward { get; set; } // Phường/Xã

        [StringLength(100)]
        public string? District { get; set; } // Quận/Huyện

        [StringLength(100)]
        public string? Province { get; set; } // Tỉnh/Thành phố

        [StringLength(1000)]
        public string? Note { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ShippingFee { get; set; } = 0;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Discount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal FinalAmount { get; set; } // TotalAmount + ShippingFee - Discount

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // COD, BankTransfer, VNPay, etc.

        [StringLength(50)]
        public string? PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Failed

        [Column(TypeName = "datetime")]
        public DateTime? PaymentDate { get; set; }

        [StringLength(100)]
        public string? TransactionID { get; set; } // Mã giao dịch từ payment gateway

        [Required]
        [StringLength(50)]
        public string OrderStatus { get; set; } = "Pending";
        // Pending, Confirmed, Processing, Shipping, Delivered, Cancelled

        [Column(TypeName = "datetime")]
        public DateTime OrderDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ConfirmedDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ShippedDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeliveredDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CancelledDate { get; set; }

        [StringLength(500)]
        public string? CancelReason { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedDate { get; set; }

        // Navigation
        public virtual ICollection<TbOrderDetail> TbOrderDetails { get; set; }

        // Helper method
        private static string GenerateOrderCode()
        {
            return "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        [NotMapped]
        public string StatusBadgeClass
        {
            get
            {
                return OrderStatus switch
                {
                    "Pending" => "badge-warning",
                    "Confirmed" => "badge-info",
                    "Processing" => "badge-primary",
                    "Shipping" => "badge-info",
                    "Delivered" => "badge-success",
                    "Cancelled" => "badge-danger",
                    _ => "badge-secondary"
                };
            }
        }

        [NotMapped]
        public string PaymentStatusBadgeClass
        {
            get
            {
                return PaymentStatus switch
                {
                    "Paid" => "badge-success",
                    "Pending" => "badge-warning",
                    "Failed" => "badge-danger",
                    _ => "badge-secondary"
                };
            }
        }
    }
}