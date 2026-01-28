namespace StationeryManagementSystem.Models.ViewModels;

public class ItemListViewModel
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;
    public string? Category { get; set; }
    public int AvailableQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsActive { get; set; }
}

public class CreateItemViewModel
{
    public string ItemName { get; set; } = null!;
    public string? Category { get; set; }
    public int AvailableQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
}

public class EditItemViewModel
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;
    public string? Category { get; set; }
    public int AvailableQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsActive { get; set; }
}
