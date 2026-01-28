using System;
using System.ComponentModel.DataAnnotations;

namespace StationeryManagementSystem.Models.ViewModels;

public class RoleThresholdViewModel
{
    public int ThresholdId { get; set; }

    [Required]
    [MaxLength(20)]
    [Display(Name = "Role")]
    public string Role { get; set; } = null!;

    [Required]
    [Display(Name = "Max Amount (?)")]
    [Range(0, 9999999.99, ErrorMessage = "Amount must be between ?0 and ?9,999,999.99")]
    public decimal MaxAmount { get; set; }

    [MaxLength(255)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; }

    [Display(Name = "Last Updated")]
    public DateTime? UpdatedAt { get; set; }
}

public class UpdateRoleThresholdViewModel
{
    [Required]
    public int ThresholdId { get; set; }

    [Required]
    [Display(Name = "Max Amount (?)")]
    [Range(0, 9999999.99, ErrorMessage = "Amount must be between ?0 and ?9,999,999.99")]
    public decimal MaxAmount { get; set; }

    [MaxLength(255)]
    [Display(Name = "Description")]
    public string? Description { get; set; }
}
