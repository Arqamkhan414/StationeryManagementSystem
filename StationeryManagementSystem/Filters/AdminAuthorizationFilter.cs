using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StationeryManagementSystem.Filters;

/// <summary>
/// Authorization filter to ensure user is authenticated as Admin.
/// Redirects to login if session is invalid or expired.
/// </summary>
public class AdminAuthorizationFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var employeeNo = context.HttpContext.Session.GetInt32("EmployeeNo");
        var role = context.HttpContext.Session.GetString("Role");

        // Check if session is valid and user is Admin
        if (!employeeNo.HasValue || string.IsNullOrEmpty(role) || !string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            // Redirect to login
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}

/// <summary>
/// Authorization attribute for Admin-only endpoints.
/// Prevents access to /Admin URLs without proper authentication and authorization.
/// Redirects to login page if unauthorized.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AdminAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var employeeNo = context.HttpContext.Session.GetInt32("EmployeeNo");
        var role = context.HttpContext.Session.GetString("Role");

        if (!employeeNo.HasValue || string.IsNullOrEmpty(role) || !string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            context.HttpContext.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            context.HttpContext.Response.Headers["Pragma"] = "no-cache";
            context.HttpContext.Response.Headers["Expires"] = "0";
            
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}
