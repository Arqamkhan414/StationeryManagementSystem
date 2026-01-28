using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace StationeryManagementSystem.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class EmployeeAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var employeeNo = context.HttpContext.Session.GetInt32("EmployeeNo");
        var role = context.HttpContext.Session.GetString("Role");

        // Check if session is valid
        if (!employeeNo.HasValue || string.IsNullOrEmpty(role))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        // Prevent admin access to employee panel
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new RedirectToActionResult("Index", "Admin", null);
            return;
        }

        // Only allow Employee role
        if (!role.Equals("Employee", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ForbidResult();
            return;
        }
    }
}
