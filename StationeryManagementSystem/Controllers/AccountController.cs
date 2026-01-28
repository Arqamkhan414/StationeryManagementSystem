using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StationeryManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Helpers;
using StationeryManagementSystem.Filters;

namespace StationeryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly StationeryDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(StationeryDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            var employeeNo = HttpContext.Session.GetInt32("EmployeeNo");
            if (employeeNo.HasValue)
            {
                var role = HttpContext.Session.GetString("Role");
                if (role?.Equals("Admin", System.StringComparison.OrdinalIgnoreCase) == true)
                    return RedirectToAction("Index", "Admin");
                else
                    return RedirectToAction("Dashboard", "Employee");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(int EmployeeNo, string Password)
        {
            if (EmployeeNo <= 0 || string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(string.Empty, "Employee number and password are required.");
                return View();
            }

            var user = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EmployeeNo == EmployeeNo)
                .ConfigureAwait(false);

            if (user == null || !user.IsActive)
            {
                _logger.LogWarning($"Login attempt for invalid or inactive user: {EmployeeNo}");
                ModelState.AddModelError(string.Empty, "Invalid credentials or account is disabled.");
                return View();
            }

            var storedHash = user.PasswordHash;

            if (string.IsNullOrWhiteSpace(storedHash) || !PasswordHelper.IsValidBCryptHash(storedHash))
            {
                _logger.LogWarning($"Invalid password hash for user {EmployeeNo}");
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return View();
            }

            bool isValidPassword = false;
            try
            {
                isValidPassword = BCrypt.Net.BCrypt.Verify(Password, storedHash);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BCrypt verification error for user {EmployeeNo}: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An error occurred. Please try again.");
                return View();
            }

            if (!isValidPassword)
            {
                _logger.LogWarning($"Failed login attempt for user {EmployeeNo}");
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return View();
            }

            _logger.LogInformation($"Successful login for user {EmployeeNo} with role {user.Role}");

            HttpContext.Session.SetInt32("EmployeeNo", user.EmployeeNo);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("Name", user.Name);

            if (user.Role.Equals("Admin", System.StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Dashboard", "Employee");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            var employeeNo = HttpContext.Session.GetInt32("EmployeeNo");
            var role = HttpContext.Session.GetString("Role");
            
            _logger.LogInformation($"Logout for user {employeeNo} ({role})");
            
            HttpContext.Session.Clear();
            
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            
            return RedirectToAction("Login");
        }
    }
}
