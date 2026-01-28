using Microsoft.AspNetCore.Mvc;
using StationeryManagementSystem.Filters;

namespace StationeryManagementSystem.Controllers;

/// <summary>
/// Error handling controller for global error scenarios
/// </summary>
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [Route("Error/{statusCode}")]
    public IActionResult HandleError(int statusCode)
    {
        _logger.LogWarning($"HTTP Error {statusCode}");

        switch (statusCode)
        {
            case 404:
                return View("NotFound");
            case 403:
            case 401:
                return RedirectToAction("Login", "Account");
            case 500:
                return View("ServerError");
            default:
                return View("Error");
        }
    }

    [Route("Error")]
    public IActionResult Error()
    {
        return View("Error");
    }

    /// <summary>
    /// Shows access denied page for unauthorized access
    /// </summary>
    [Route("AccessDenied")]
    public IActionResult AccessDenied()
    {
        _logger.LogWarning("Unauthorized access attempt");
        return View();
    }
}
