using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models.EF;
[Table("tb_UserNotification")]
public class TbUserNotification
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int NotificationID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [Required]
    [StringLength(1000)]
    public string Content { get; set; }

    [StringLength(50)]
    public string? Type { get; set; }

    public int? RelatedID { get; set; }

    public bool IsRead { get; set; } = false;

    [Column(TypeName = "datetime")]
    public DateTime? ReadDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [ForeignKey("UserID")]
    public virtual TbUser? User { get; set; }
}
