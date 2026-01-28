namespace StationeryManagementSystem.Models.ViewModels;

public class ItemWiseCostReportViewModel
{
    public string ItemName { get; set; } = null!;
    public int TotalQuantity { get; set; }
    public decimal TotalCost { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PercentageOfTotal { get; set; }
}

public class ReportsDashboardViewModel
{
    public List<ItemWiseCostReportViewModel> ItemWiseCostReport { get; set; } = new();
    public decimal TotalCost { get; set; }
    public int TotalApprovedRequests { get; set; }
    public int TotalItems { get; set; }
    public DateTime GeneratedDate { get; set; }
}

public class CostSummaryViewModel
{
    public decimal TotalCost { get; set; }
    public int TotalQuantity { get; set; }
    public int TotalItems { get; set; }
    public int TotalApprovedRequests { get; set; }
    public decimal AverageCostPerItem { get; set; }
    public DateTime GeneratedDate { get; set; }
}
