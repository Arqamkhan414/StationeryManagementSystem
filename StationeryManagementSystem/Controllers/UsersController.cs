using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Services;
using StationeryManagementSystem.Filters;
using Microsoft.Extensions.Logging;

namespace StationeryManagementSystem.Controllers
{
    [AdminAuthorize]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Employee model, [FromForm] string Password, CancellationToken cancellationToken = default)
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid employee data.");
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return BadRequest(ModelState);
            }

            try
            {
                // Ensure password is hashed and user is created via service
                await _userService.CreateUserAsync(model, Password, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation($"New user created: {model.EmployeeNo}");

                // Redirect to admin dashboard or users list
                return RedirectToAction("Users", "Admin");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating user: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Failed to create user. Please try again.");
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePassword([FromForm] int EmployeeNo, [FromForm] string NewPassword, CancellationToken cancellationToken = default)
        {
            if (EmployeeNo <= 0)
            {
                ModelState.AddModelError(string.Empty, "Invalid employee number.");
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                ModelState.AddModelError("NewPassword", "New password is required.");
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _userService.UpdatePasswordAsync(EmployeeNo, NewPassword, cancellationToken).ConfigureAwait(false);
                if (!updated)
                {
                    return NotFound("User not found.");
                }

                _logger.LogInformation($"Password updated for user: {EmployeeNo}");
                return RedirectToAction("Users", "Admin");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating password for user {EmployeeNo}: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Failed to update password. Please try again.");
                return BadRequest(ModelState);
            }
        }
    }
}
