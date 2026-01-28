using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Models.ViewModels;
using StationeryManagementSystem.Services;
using StationeryManagementSystem.Filters;
using StationeryManagementSystem.Helpers;
using System.Threading.Tasks;

namespace StationeryManagementSystem.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly StationeryDbContext _context;
        private readonly IRequestService _requestService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(StationeryDbContext context, IRequestService requestService, INotificationService notificationService, ILogger<AdminController> logger)
        {
            _context = context;
            _requestService = requestService;
            _notificationService = notificationService;
            _logger = logger;
        }

        private int? GetCurrentAdminEmployeeNo()
        {
            return HttpContext.Session.GetInt32("EmployeeNo");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var empNo = GetCurrentAdminEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var totalUsers = _context.Employees.Count();
            var stationeryItems = _context.StationeryItems.Count(i => i.IsActive);
            var pendingRequests = _context.StationeryRequests.Count(r => r.Status == "Pending");
            var totalRequests = _context.StationeryRequests.Count();

            var statistics = new DashboardStatisticsViewModel
            {
                TotalUsers = totalUsers,
                StationeryItems = stationeryItems,
                PendingRequests = pendingRequests,
                TotalRequests = totalRequests
            };

            var unreadCount = await _notificationService.GetUnreadCountAsync(empNo.Value).ConfigureAwait(false);

            ViewBag.EmployeeNo = empNo;
            ViewBag.Role = HttpContext.Session.GetString("Role");
            ViewBag.UnreadNotificationCount = unreadCount;

            return View(statistics);
        }

        #region User Management

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            var users = await _context.Employees
                .OrderBy(u => u.EmployeeNo)
                .ToListAsync()
                .ConfigureAwait(false);

            var userList = users.Select(u => new UserListViewModel
            {
                EmployeeNo = u.EmployeeNo,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                IsCurrentUser = u.EmployeeNo == currentEmployeeNo
            }).ToList();

            return View(userList);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _context.Employees
                .FirstOrDefaultAsync(u => u.EmployeeNo == id)
                .ConfigureAwait(false);

            if (user == null)
            {
                return NotFound();
            }

            var currentEmployeeNo = GetCurrentAdminEmployeeNo();
            var viewModel = new EditUserViewModel
            {
                EmployeeNo = user.EmployeeNo,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                IsCurrentUser = user.EmployeeNo == currentEmployeeNo
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(int employeeNo, string newRole)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            // Prevent admin from changing their own role
            if (employeeNo == currentEmployeeNo)
            {
                TempData["Error"] = "You cannot change your own role.";
                return RedirectToAction("EditUser", new { id = employeeNo });
            }

            var user = await _context.Employees
                .FirstOrDefaultAsync(u => u.EmployeeNo == employeeNo)
                .ConfigureAwait(false);

            if (user == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(newRole))
            {
                user.Role = newRole;
                _context.Employees.Update(user);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                _logger.LogInformation($"Admin {currentEmployeeNo} updated role for user {employeeNo} to {newRole}");
                TempData["Success"] = "User role updated successfully.";
            }

            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int employeeNo)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            // Prevent admin from disabling their own account
            if (employeeNo == currentEmployeeNo)
            {
                TempData["Error"] = "You cannot disable your own account.";
                return RedirectToAction("Users");
            }

            var user = await _context.Employees
                .FirstOrDefaultAsync(u => u.EmployeeNo == employeeNo)
                .ConfigureAwait(false);

            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = !user.IsActive;
            _context.Employees.Update(user);
            await _context.SaveChangesAsync().ConfigureAwait(false);

            string action = user.IsActive ? "enabled" : "disabled";
            _logger.LogInformation($"Admin {currentEmployeeNo} {action} user {employeeNo}");
            TempData["Success"] = $"User {action} successfully.";

            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View(new CreateUserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Log the attempt
                Console.WriteLine($"[CREATE USER] Attempt: EmployeeNo={model.EmployeeNo}, Name={model.Name}, Email={model.Email}");
                _logger.LogInformation($"Creating user: {model.EmployeeNo}, {model.Name}, {model.Email}");
                
                // Check if user already exists by EmployeeNo
                var existingByEmployeeNo = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeNo == model.EmployeeNo)
                    .ConfigureAwait(false);
                
                if (existingByEmployeeNo != null)
                {
                    _logger.LogWarning($"User creation failed: EmployeeNo {model.EmployeeNo} already exists");
                    ModelState.AddModelError("EmployeeNo", "Employee number already exists.");
                    return View(model);
                }

                // Check if user already exists by Email
                var existingByEmail = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email.ToLower() == model.Email.ToLower())
                    .ConfigureAwait(false);
                
                if (existingByEmail != null)
                {
                    _logger.LogWarning($"User creation failed: Email {model.Email} already registered");
                    ModelState.AddModelError("Email", "Email address already registered.");
                    return View(model);
                }

                // Hash the password
                var passwordHash = PasswordHelper.GenerateHash(model.Password);
                Console.WriteLine($"[CREATE USER] Password hashed successfully");

                // Create new user with ALL required properties
                // ? FIXED: SuperiorEmployeeNo set to NULL (not 0) to avoid FK constraint issues
                var newUser = new Employee
                {
                    EmployeeNo = model.EmployeeNo,
                    Name = model.Name.Trim(),
                    Email = model.Email.Trim().ToLower(),
                    Role = model.Role,
                    PasswordHash = passwordHash,
                    IsActive = true,
                    SuperiorEmployeeNo = null, // ? NULL instead of 0 to avoid FK violations
                    CreatedAt = DateTime.Now
                };

                Console.WriteLine($"[CREATE USER] Employee object created with all properties");
                _logger.LogInformation($"Employee object created: EmployeeNo={newUser.EmployeeNo}, Name={newUser.Name}, Email={newUser.Email}, Role={newUser.Role}");
                
                // Add to context
                _context.Employees.Add(newUser);
                Console.WriteLine($"[CREATE USER] Employee added to DbContext");
                
                // Save with detailed error handling
                var changes = await _context.SaveChangesAsync().ConfigureAwait(false);
                Console.WriteLine($"[CREATE USER] SaveChangesAsync completed. {changes} records affected.");
                _logger.LogInformation($"User saved successfully. {changes} records affected.");
                
                // Create welcome notification
                try
                {
                    var notification = new Notification
                    {
                        EmployeeNo = newUser.EmployeeNo,
                        Message = $"Welcome {newUser.Name}! Your account has been created. Role: {newUser.Role}",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    
                    _context.Notifications.Add(notification);
                    await _context.SaveChangesAsync().ConfigureAwait(false);
                    Console.WriteLine($"[CREATE USER] Welcome notification created");
                }
                catch (Exception notifEx)
                {
                    // Notification error is not critical
                    Console.WriteLine($"[CREATE USER] Notification error (non-critical): {notifEx.Message}");
                    _logger.LogWarning($"Notification creation failed (non-critical): {notifEx.Message}");
                }

                _logger.LogInformation($"Admin {currentEmployeeNo} created new user: {model.EmployeeNo} - {model.Name}");
                TempData["SuccessMessage"] = $"User '{model.Name}' created successfully!";
                return RedirectToAction("Users", "Admin");
            }
            catch (DbUpdateException dbEx) when (dbEx.InnerException?.Message?.Contains("FK_Users_Superior") == true)
            {
                // ? FIXED: Specific handling for foreign key error
                _logger.LogError($"Foreign key error creating user: {dbEx.InnerException?.Message}");
                ModelState.AddModelError("", 
                    "Cannot set superior employee. Please ensure the superior exists or contact the system administrator.");
                return View(model);
            }
            catch (DbUpdateException dbEx)
            {
                // Get detailed error information
                var errorDetails = new System.Text.StringBuilder();
                errorDetails.AppendLine("Database Update Error:");
                
                var innerEx = dbEx.InnerException;
                var depth = 0;
                
                while (innerEx != null && depth < 5)
                {
                    errorDetails.AppendLine($"Level {depth}: {innerEx.GetType().Name}: {innerEx.Message}");
                    
                    if (innerEx is Microsoft.Data.SqlClient.SqlException sqlEx)
                    {
                        errorDetails.AppendLine($"SQL Error Number: {sqlEx.Number}");
                        errorDetails.AppendLine($"SQL Procedure: {sqlEx.Procedure}");
                        errorDetails.AppendLine($"SQL Line Number: {sqlEx.LineNumber}");
                    }
                    
                    innerEx = innerEx.InnerException;
                    depth++;
                }
                
                // Log full error
                Console.WriteLine($"[CREATE USER] DB ERROR:\n{errorDetails}");
                _logger.LogError($"Database error creating user: {errorDetails}");
                
                // User-friendly message
                ModelState.AddModelError("", $"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}");
                return View(model);
            }
            catch (Exception ex)
            {
                // Log full exception
                Console.WriteLine($"[CREATE USER] GENERAL ERROR: {ex.ToString()}");
                _logger.LogError(ex, $"Unexpected error creating user");
                
                ModelState.AddModelError("", $"Error creating user: {ex.Message}");
                return View(model);
            }
        }

        #endregion

        #region Fallback Methods

        /// <summary>
        /// Fallback method to create user with raw SQL if EF Core fails
        /// </summary>
        private async Task<bool> CreateUserWithRawSql(CreateUserViewModel model)
        {
            try
            {
                Console.WriteLine($"[FALLBACK RAW SQL] Attempting to create user: {model.EmployeeNo}");
                
                var sql = @"
                    IF NOT EXISTS (SELECT 1 FROM Users WHERE EmployeeNo = @EmployeeNo OR Email = @Email)
                    BEGIN
                        INSERT INTO Users (EmployeeNo, Name, Email, Role, PasswordHash, IsActive, SuperiorEmployeeNo, CreatedAt)
                        VALUES (@EmployeeNo, @Name, @Email, @Role, @PasswordHash, 1, 0, GETDATE())
                        SELECT 1
                    END
                    ELSE
                    BEGIN
                        SELECT 0
                    END";
                
                var passwordHash = PasswordHelper.GenerateHash(model.Password);
                
                var parameters = new[]
                {
                    new Microsoft.Data.SqlClient.SqlParameter("@EmployeeNo", model.EmployeeNo),
                    new Microsoft.Data.SqlClient.SqlParameter("@Name", model.Name.Trim()),
                    new Microsoft.Data.SqlClient.SqlParameter("@Email", model.Email.Trim().ToLower()),
                    new Microsoft.Data.SqlClient.SqlParameter("@Role", model.Role),
                    new Microsoft.Data.SqlClient.SqlParameter("@PasswordHash", passwordHash)
                };
                
                var result = await _context.Database.ExecuteSqlRawAsync(sql, parameters).ConfigureAwait(false);
                
                if (result > 0)
                {
                    Console.WriteLine($"[FALLBACK RAW SQL] User created successfully via raw SQL");
                    _logger.LogInformation($"User {model.EmployeeNo} created successfully via raw SQL fallback");
                    return true;
                }
                else
                {
                    Console.WriteLine($"[FALLBACK RAW SQL] User already exists");
                    _logger.LogWarning($"User {model.EmployeeNo} already exists");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FALLBACK RAW SQL] Error: {ex.Message}");
                _logger.LogError($"Raw SQL error: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Item Management

        [HttpGet]
        public async Task<IActionResult> Items()
        {
            var items = await _context.StationeryItems
                .OrderBy(i => i.ItemName)
                .ToListAsync()
                .ConfigureAwait(false);

            var itemList = items.Select(i => new ItemListViewModel
            {
                ItemId = i.ItemId,
                ItemName = i.ItemName,
                Category = i.Category,
                AvailableQuantity = i.AvailableQuantity,
                UnitPrice = i.UnitPrice,
                IsActive = i.IsActive
            }).ToList();

            return View(itemList);
        }

        [HttpGet]
        public IActionResult CreateItem()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateItem(CreateItemViewModel model)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            if (model.AvailableQuantity < 0)
            {
                ModelState.AddModelError("AvailableQuantity", "Quantity cannot be negative.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = new StationeryItem
            {
                ItemName = model.ItemName,
                Category = model.Category,
                AvailableQuantity = model.AvailableQuantity,
                UnitPrice = model.UnitPrice,
                IsActive = true
            };

            _context.StationeryItems.Add(item);
            await _context.SaveChangesAsync().ConfigureAwait(false);

            _logger.LogInformation($"Admin {currentEmployeeNo} created new item: {item.ItemName}");
            TempData["Success"] = "Item created successfully.";

            return RedirectToAction("Items");
        }

        [HttpGet]
        public async Task<IActionResult> EditItem(int id)
        {
            var item = await _context.StationeryItems
                .FirstOrDefaultAsync(i => i.ItemId == id)
                .ConfigureAwait(false);

            if (item == null)
            {
                return NotFound();
            }

            var viewModel = new EditItemViewModel
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                Category = item.Category,
                AvailableQuantity = item.AvailableQuantity,
                UnitPrice = item.UnitPrice,
                IsActive = item.IsActive
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(int id, EditItemViewModel model)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            if (id != model.ItemId)
            {
                return BadRequest();
            }

            if (model.AvailableQuantity < 0)
            {
                ModelState.AddModelError("AvailableQuantity", "Quantity cannot be negative.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var item = await _context.StationeryItems
                .FirstOrDefaultAsync(i => i.ItemId == id)
                .ConfigureAwait(false);

            if (item == null)
            {
                return NotFound();
            }

            item.ItemName = model.ItemName;
            item.Category = model.Category;
            item.AvailableQuantity = model.AvailableQuantity;
            item.UnitPrice = model.UnitPrice;

            _context.StationeryItems.Update(item);
            await _context.SaveChangesAsync().ConfigureAwait(false);

            _logger.LogInformation($"Admin {currentEmployeeNo} updated item {id}: {item.ItemName}");
            TempData["Success"] = "Item updated successfully.";

            return RedirectToAction("Items");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleItemStatus(int itemId)
        {
            var currentEmployeeNo = GetCurrentAdminEmployeeNo();

            var item = await _context.StationeryItems
                .FirstOrDefaultAsync(i => i.ItemId == itemId)
                .ConfigureAwait(false);

            if (item == null)
            {
                return NotFound();
            }

            item.IsActive = !item.IsActive;
            _context.StationeryItems.Update(item);
            await _context.SaveChangesAsync().ConfigureAwait(false);

            string action = item.IsActive ? "enabled" : "disabled";
            _logger.LogInformation($"Admin {currentEmployeeNo} {action} item {itemId}");
            TempData["Success"] = $"Item {action} successfully.";

            return RedirectToAction("Items");
        }

        #endregion

        #region Request Management

        [HttpGet]
        public async Task<IActionResult> Requests()
        {
            var requests = await _requestService.GetPendingRequestsAsync().ConfigureAwait(false);

            var requestList = requests.Select(r => new RequestListViewModel
            {
                RequestId = r.RequestId,
                EmployeeNo = r.EmployeeNo,
                RequesterName = r.Requester?.Name,
                RequesterEmail = r.Requester?.Email,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                TotalAmount = r.TotalAmount,
                ItemCount = r.RequestItems.Count
            }).ToList();

            return View(requestList);
        }

        [HttpGet]
        public async Task<IActionResult> RequestHistory()
        {
            var requests = await _requestService.GetRequestHistoryAsync().ConfigureAwait(false);

            var historyList = new List<RequestHistoryItemViewModel>();
            foreach (var request in requests)
            {
                foreach (var item in request.RequestItems)
                {
                    historyList.Add(new RequestHistoryItemViewModel
                    {
                        RequestId = request.RequestId,
                        EmployeeNo = request.EmployeeNo,
                        EmployeeName = request.Requester?.Name,
                        ItemName = item.Item?.ItemName,
                        QuantityRequested = item.QuantityRequested,
                        Status = request.Status,
                        ActionDate = request.ApprovedAt ?? request.CreatedAt
                    });
                }
            }

            return View(historyList.OrderByDescending(h => h.ActionDate).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> RequestDetail(int id)
        {
            var request = await _requestService.GetRequestByIdAsync(id).ConfigureAwait(false);

            if (request == null)
            {
                return NotFound();
            }

            // Fetch CancelledBy employee if applicable
            Employee? cancelledByEmployee = null;
            if (request.CancelledByEmployeeNo.HasValue)
            {
                cancelledByEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeNo == request.CancelledByEmployeeNo.Value)
                    .ConfigureAwait(false);
            }

            var viewModel = new RequestDetailViewModel
            {
                RequestId = request.RequestId,
                EmployeeNo = request.EmployeeNo,
                RequesterName = request.Requester?.Name,
                RequesterEmail = request.Requester?.Email,
                Status = request.Status,
                CreatedAt = request.CreatedAt,
                TotalAmount = request.TotalAmount,
                ApprovedByEmployeeNo = request.ApprovedByEmployeeNo,
                ApprovedByName = request.ApprovedBy?.Name,
                ApprovedAt = request.ApprovedAt,
                WithdrawnAt = request.WithdrawnAt,
                CancellationRequestedAt = request.CancellationRequestedAt,
                CancelledAt = request.CancelledAt,
                CancelledByEmployeeNo = request.CancelledByEmployeeNo,
                CancelledByName = cancelledByEmployee?.Name,
                RejectionReason = request.RejectionReason,
                CancellationReason = request.CancellationReason,
                Items = request.RequestItems.Select(ri => new RequestItemDetailViewModel
                {
                    RequestItemId = ri.RequestItemId,
                    ItemId = ri.ItemId,
                    ItemName = ri.Item?.ItemName ?? "Unknown",
                    QuantityRequested = ri.QuantityRequested,
                    AvailableQuantity = ri.Item?.AvailableQuantity ?? 0,
                    HasSufficientStock = (ri.Item?.AvailableQuantity ?? 0) >= ri.QuantityRequested,
                    UnitPrice = ri.UnitPrice
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            var approverEmployeeNo = GetCurrentAdminEmployeeNo();

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "Pending")
            {
                TempData["Error"] = "Only pending requests can be approved.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            bool hasSufficientStock = true;
            foreach (var item in request.RequestItems)
            {
                if ((item.Item?.AvailableQuantity ?? 0) < item.QuantityRequested)
                {
                    hasSufficientStock = false;
                    break;
                }
            }

            if (!hasSufficientStock)
            {
                TempData["Error"] = "Cannot approve: Insufficient stock for one or more items.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var approved = await _requestService.ApproveRequestAsync(requestId, approverEmployeeNo.Value).ConfigureAwait(false);

            if (!approved)
            {
                TempData["Error"] = "Failed to approve request. Please try again.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            await _notificationService.CreateNotificationAsync(
                approverEmployeeNo.Value,
                $"You have approved request #{requestId}. Stock has been deducted.",
                default).ConfigureAwait(false);

            TempData["Success"] = "Request approved successfully. Stock has been deducted.";
            return RedirectToAction("Requests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int requestId, string rejectionReason)
        {
            var approverEmployeeNo = GetCurrentAdminEmployeeNo();

            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                TempData["Error"] = "Rejection reason is required.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "Pending")
            {
                TempData["Error"] = "Only pending requests can be rejected.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var rejected = await _requestService.RejectRequestAsync(requestId, approverEmployeeNo.Value, rejectionReason).ConfigureAwait(false);

            if (!rejected)
            {
                TempData["Error"] = "Failed to reject request. Please try again.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            await _notificationService.CreateNotificationAsync(
                approverEmployeeNo.Value,
                $"You have rejected request #{requestId}. Reason: {rejectionReason}",
                default).ConfigureAwait(false);

            TempData["Success"] = "Request rejected successfully.";

            return RedirectToAction("Requests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveCancellation(int requestId)
        {
            var approverEmployeeNo = GetCurrentAdminEmployeeNo();

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "CancelRequested")
            {
                TempData["Error"] = "Only requests pending cancellation approval can be approved.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var approved = await _requestService.ApproveCancellationAsync(requestId, approverEmployeeNo.Value).ConfigureAwait(false);

            if (!approved)
            {
                TempData["Error"] = "Failed to approve cancellation. Please try again.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            _logger.LogInformation($"Admin {approverEmployeeNo} approved cancellation for request #{requestId}");
            TempData["Success"] = "Cancellation approved successfully. Stock has been restored.";

            return RedirectToAction("Requests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectCancellation(int requestId)
        {
            var approverEmployeeNo = GetCurrentAdminEmployeeNo();

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "CancelRequested")
            {
                TempData["Error"] = "Only requests pending cancellation approval can be rejected.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var rejected = await _requestService.RejectCancellationAsync(requestId, approverEmployeeNo.Value).ConfigureAwait(false);

            if (!rejected)
            {
                TempData["Error"] = "Failed to reject cancellation. Please try again.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            _logger.LogInformation($"Admin {approverEmployeeNo} rejected cancellation for request #{requestId}");
            TempData["Success"] = "Cancellation request rejected. Request status reverted to Approved.";

            return RedirectToAction("Requests");
        }

        #endregion

    }
}
