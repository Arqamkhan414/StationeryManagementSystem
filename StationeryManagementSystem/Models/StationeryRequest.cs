using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StationeryManagementSystem.Models;

[Table("StationeryRequests")]
public partial class StationeryRequest
{
    [Key]
    [Column("RequestId")]
    public int RequestId { get; set; }

    [Required]
    [Column("EmployeeNo")]
    public int EmployeeNo { get; set; }

    [Column("TotalAmount")]
    public decimal? TotalAmount { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("Status")]
    public string Status { get; set; } = "Pending";

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("ApprovedByEmployeeNo")]
    public int? ApprovedByEmployeeNo { get; set; }

    [Column("ApprovedAt")]
    public DateTime? ApprovedAt { get; set; }

    [Column("RejectionReason")]
    [MaxLength(500)]
    public string? RejectionReason { get; set; }


    [Column("WithdrawnAt")]
    public DateTime? WithdrawnAt { get; set; }

    [Column("CancellationRequestedAt")]
    public DateTime? CancellationRequestedAt { get; set; }

    [Column("CancellationReason")]
    [MaxLength(500)]
    public string? CancellationReason { get; set; }

    [Column("CancelledAt")]
    public DateTime? CancelledAt { get; set; }

    [Column("CancelledByEmployeeNo")]
    public int? CancelledByEmployeeNo { get; set; }

    // Navigation properties
    [ForeignKey("EmployeeNo")]
    public virtual Employee? Requester { get; set; }

    [ForeignKey("ApprovedByEmployeeNo")]
    public virtual Employee? ApprovedBy { get; set; }

    [ForeignKey("CancelledByEmployeeNo")]
    public virtual Employee? CancelledBy { get; set; }

    public virtual ICollection<RequestItem> RequestItems { get; set; } = new List<RequestItem>();
}
