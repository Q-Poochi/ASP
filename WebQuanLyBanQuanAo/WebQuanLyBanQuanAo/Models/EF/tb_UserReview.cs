using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models.EF;
[Table("tb_UserReview")]
public class TbUserReview
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ReviewID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int ProductID { get; set; }

    public int? OrderID { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(200)]
    public string? ReviewTitle { get; set; }

    [StringLength(2000)]
    public string? ReviewContent { get; set; }

    public bool IsVerifiedPurchase { get; set; } = false;

    public bool IsApproved { get; set; } = false;

    [Column(TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    [ForeignKey("UserID")]
    public virtual TbUser? User { get; set; }

    [ForeignKey("ProductID")]
    public virtual TbProduct? Product { get; set; }

    [ForeignKey("OrderID")]
    public virtual TbOrder? Order { get; set; }
}