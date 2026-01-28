using System.ComponentModel.DataAnnotations;

namespace StationeryManagementSystem.Models.ViewModels;

public class UserListViewModel
{
    public int EmployeeNo { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool IsCurrentUser { get; set; }
}

public class EditUserViewModel
{
    public int EmployeeNo { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool IsCurrentUser { get; set; }
}

public class CreateUserViewModel
{
    [Required(ErrorMessage = "Employee Number is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee number must be valid")]
    [Display(Name = "Employee Number")]
    public int EmployeeNo { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(256)]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [StringLength(50)]
    [Display(Name = "Role")]
    public string Role { get; set; } = "Employee";

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
