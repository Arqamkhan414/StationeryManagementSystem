using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models;

[Table("RequestItems")]
public class RequestItem
{
    [Key]
    [Column("RequestItemId")]
    public int RequestItemId { get; set; }

    [Required]
    [Column("RequestId")]
    public int RequestId { get; set; }

    [Required]
    [Column("ItemId")]
    public int ItemId { get; set; }

    [Required]
    [Column("QuantityRequested")]
    public int QuantityRequested { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

    // Navigation properties
    [ForeignKey("RequestId")]
    public virtual StationeryRequest? Request { get; set; }

    [ForeignKey("ItemId")]
    public virtual StationeryItem? Item { get; set; }
}
