using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MemberService.Core.Entity;

namespace ServiceAppDotNet.MemberService.Core.Entity;

[Table("member")]
public class Member
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("birth_date")]
    public DateOnly? BirthDate { get; set; }

    [Column("photo")]
    public string? Photo { get; set; }

    [Required]
    [Column("service_type")]
    public ServiceType ServiceType { get; set; }

    [Required]
    [Column("manager_id")]
    public string ManagerId { get; set; } = string.Empty;
}