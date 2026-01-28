namespace StationeryManagementSystem.Models.ViewModels;

public class RequestListViewModel
{
    public int RequestId { get; set; }
    public int EmployeeNo { get; set; }
    public string? RequesterName { get; set; }
    public string? RequesterEmail { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public decimal? TotalAmount { get; set; }
    public int ItemCount { get; set; }
}

public class RequestDetailViewModel
{
    public int RequestId { get; set; }
    public int EmployeeNo { get; set; }
    public string? RequesterName { get; set; }
    public string? RequesterEmail { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public decimal? TotalAmount { get; set; }
    public int? ApprovedByEmployeeNo { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? WithdrawnAt { get; set; }
    public DateTime? CancellationRequestedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public int? CancelledByEmployeeNo { get; set; }
    public string? CancelledByName { get; set; }
    public string? RejectionReason { get; set; }
    public string? CancellationReason { get; set; }
    public List<RequestItemDetailViewModel> Items { get; set; } = new();
}

public class RequestItemDetailViewModel
{
    public int RequestItemId { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;
    public int QuantityRequested { get; set; }
    public int AvailableQuantity { get; set; }
    public bool HasSufficientStock { get; set; }
    public decimal? UnitPrice { get; set; }
}

public class ApproveRejectRequestViewModel
{
    public int RequestId { get; set; }
    public string Status { get; set; } = null!; // "Approve" or "Reject"
    public string? RejectionReason { get; set; }
}

public class RequestHistoryItemViewModel
{
    public int RequestId { get; set; }
    public int EmployeeNo { get; set; }
    public string? EmployeeName { get; set; }
    public string? ItemName { get; set; }
    public int QuantityRequested { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? ActionDate { get; set; }
}
