using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models;

[Table("RoleThresholds")]
public class RoleThreshold
{
    [Key]
    [Column("ThresholdId")]
    public int ThresholdId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("Role")]
    public string Role { get; set; } = null!;

    [Required]
    [Column("MaxAmount")]
    public decimal MaxAmount { get; set; }

    [MaxLength(255)]
    [Column("Description")]
    public string? Description { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("UpdatedAt")]
    public DateTime? UpdatedAt { get; set; }
}
