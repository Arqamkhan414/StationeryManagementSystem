using System.ComponentModel.DataAnnotations;
using StationeryManagementSystem.Models;

namespace StationeryManagementSystem.Models.ViewModels;

public class EmployeeDashboardViewModel
{
    public int EmployeeNo { get; set; }
    public string EmployeeName { get; set; } = null!;
    public string EmployeeEmail { get; set; } = null!;
    public string Role { get; set; } = null!;
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int CancelledRequests { get; set; }
    public List<StationeryRequest> RecentRequests { get; set; } = new();
}

public class RequestStatusViewModel
{
    public int RequestId { get; set; }
    public int EmployeeNo { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
    public List<RequestItemStatusViewModel> Items { get; set; } = new();
    public DateTime? ApprovedAt { get; set; }
    public DateTime? WithdrawnAt { get; set; }
    public DateTime? CancellationRequestedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? RejectionReason { get; set; }
    public string? CancellationReason { get; set; }

    public string StatusColor => Status switch
    {
        "Pending" => "warning",
        "Approved" => "success",
        "Rejected" => "danger",
        "Withdrawn" => "secondary",
        "CancelRequested" => "info",
        "Cancelled" => "secondary",
        _ => "info"
    };

    public string StatusIcon => Status switch
    {
        "Pending" => "fas fa-hourglass-half",
        "Approved" => "fas fa-check-circle",
        "Rejected" => "fas fa-times-circle",
        "Withdrawn" => "fas fa-times",
        "CancelRequested" => "fas fa-clock",
        "Cancelled" => "fas fa-ban",
        _ => "fas fa-info-circle"
    };
}

public class RequestItemStatusViewModel
{
    public string ItemName { get; set; } = null!;
    public int QuantityRequested { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal ItemTotal { get; set; }
}

public class CreateRequestItemViewModel
{
    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item")]
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10000")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "From date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "From Date")]
    public DateTime FromDate { get; set; }

    [Required(ErrorMessage = "To date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "To Date")]
    public DateTime ToDate { get; set; }
}

public class NewStationeryRequestViewModel
{
    [Required(ErrorMessage = "Item is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid item")]
    [Display(Name = "Stationery Item")]
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10000")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "From date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "From Date")]
    public DateTime FromDate { get; set; }

    [Required(ErrorMessage = "To date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "To Date")]
    public DateTime ToDate { get; set; }

    public string? ErrorMessage { get; set; }
    public bool ExceedsThreshold { get; set; }
    public decimal CalculatedTotal { get; set; }
    public decimal RoleThreshold { get; set; }
}

public class CancellationRequestViewModel
{
    public int RequestId { get; set; }
    public string RequestStatus { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }

    [Required(ErrorMessage = "Please provide a reason for cancellation")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Reason must be between 10 and 500 characters")]
    [Display(Name = "Reason for Cancellation")]
    public string? CancellationReason { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Old password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Old Password")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
