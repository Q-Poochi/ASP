using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models.EF;
[Table("tb_UserWishlist")]
public class TbUserWishlist
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int WishlistID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int ProductID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [ForeignKey("UserID")]
    public virtual TbUser? User { get; set; }

    [ForeignKey("ProductID")]
    public virtual TbProduct? Product { get; set; }
}