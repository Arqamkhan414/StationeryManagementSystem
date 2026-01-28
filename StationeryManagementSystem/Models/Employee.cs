using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models;

[Table("Users")]
public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("EmployeeNo", TypeName = "int")]
    public int EmployeeNo { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    [EmailAddress]
    [Column("Email", TypeName = "nvarchar(256)")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("Role", TypeName = "nvarchar(50)")]
    public string Role { get; set; } = "Employee";

    [Required]
    [MaxLength(512)]
    [Column("PasswordHash", TypeName = "nvarchar(512)")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("SuperiorEmployeeNo", TypeName = "int")]
    public int? SuperiorEmployeeNo { get; set; } = null;

    [Required]
    [Column("CreatedAt", TypeName = "datetime2")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("IsActive", TypeName = "bit")]
    public bool IsActive { get; set; } = true;

    // Navigation property (optional)
    [ForeignKey("SuperiorEmployeeNo")]
    public virtual Employee? Superior { get; set; }
}