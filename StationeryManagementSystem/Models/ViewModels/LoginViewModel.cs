using System.ComponentModel.DataAnnotations;

namespace StationeryManagementSystem.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Employee Number is required")]
        [Display(Name = "Employee Number")]
        [Range(1, 999999, ErrorMessage = "Please enter a valid employee number")]
        public int EmployeeNo { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [MinLength(1, ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
