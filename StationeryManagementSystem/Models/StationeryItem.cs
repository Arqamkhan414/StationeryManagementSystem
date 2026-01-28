using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models;

[Table("StationeryItems")]
public partial class StationeryItem
{
    [Key]
    [Column("ItemId")]
    public int ItemId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ItemName")]
    public string ItemName { get; set; } = null!;

    [MaxLength(50)]
    [Column("Category")]
    public string? Category { get; set; }

    [Column("AvailableQuantity")]
    public int AvailableQuantity { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;
}
