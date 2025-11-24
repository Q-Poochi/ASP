using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQuanLyBanQuanAo.Models.EF;
[Table("tb_Role")]
public class TbRole
{
    public TbRole()
    {
        Users = new HashSet<TbUser>();
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int RoleID { get; set; }

    [Required]
    [StringLength(50)]
    public string RoleName { get; set; }

    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    [Column(TypeName = "datetime")]
    public DateTime? CreateDate { get; set; }

    public virtual ICollection<TbUser> Users { get; set; }
}