using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models.EF;
[Table("tb_UserAddress")]
public class TbUserAddress
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AddressID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [StringLength(100)]
    public string ReceiverName { get; set; }

    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; }

    [Required]
    [StringLength(500)]
    public string AddressLine { get; set; }

    [StringLength(100)]
    public string? Ward { get; set; }

    [Required]
    [StringLength(100)]
    public string District { get; set; }

    [Required]
    [StringLength(100)]
    public string Province { get; set; }

    public bool IsDefault { get; set; } = false;

    [StringLength(50)]
    public string? AddressType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    [ForeignKey("UserID")]
    public virtual TbUser? User { get; set; }

    [NotMapped]
    public string FullAddress
    {
        get
        {
            return $"{AddressLine}, {Ward}, {District}, {Province}";
        }
    }
}