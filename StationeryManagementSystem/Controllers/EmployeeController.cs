using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Models.ViewModels;
using StationeryManagementSystem.Services;
using StationeryManagementSystem.Filters;
using StationeryManagementSystem.Helpers;
using System.Threading.Tasks;

namespace StationeryManagementSystem.Controllers
{
    [EmployeeAuthorize]
    public class EmployeeController : Controller
    {
        private readonly StationeryDbContext _context;
        private readonly IRequestService _requestService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(StationeryDbContext context, IRequestService requestService, INotificationService notificationService, ILogger<EmployeeController> logger)
        {
            _context = context;
            _requestService = requestService;
            _notificationService = notificationService;
            _logger = logger;
        }

        private int? GetCurrentEmployeeNo()
        {
            return HttpContext.Session.GetInt32("EmployeeNo");
        }

        /// <summary>
        /// Validates that the current employee is the owner of the request.
        /// Returns Forbid() if ownership check fails.
        /// </summary>
        private async Task<IActionResult> ValidateRequestOwnershipAsync(int requestId)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);
            
            if (request == null)
            {
                return NotFound();
            }

            // Verify ownership - prevent ID tampering
            if (request.EmployeeNo != empNo.Value)
            {
                _logger.LogWarning($"Unauthorized access attempt: Employee {empNo} tried to access request {requestId} owned by {request.EmployeeNo}");
                return Forbid();
            }

            return null;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeNo == empNo.Value)
                    .ConfigureAwait(false);

                if (employee == null || !employee.IsActive)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Account");
                }

                var myRequests = await _requestService.GetRequestsByEmployeeAsync(empNo.Value).ConfigureAwait(false);
                
                var totalCount = myRequests.Count;
                var pendingCount = myRequests.Count(r => r.Status == "Pending");
                var approvedCount = myRequests.Count(r => r.Status == "Approved");
                var rejectedCount = myRequests.Count(r => r.Status == "Rejected");
                var cancelledCount = myRequests.Count(r => r.Status == "Cancelled");

                var statistics = new EmployeeDashboardViewModel
                {
                    EmployeeNo = employee.EmployeeNo,
                    EmployeeName = employee.Name,
                    EmployeeEmail = employee.Email,
                    Role = employee.Role,
                    TotalRequests = totalCount,
                    PendingRequests = pendingCount,
                    ApprovedRequests = approvedCount,
                    RejectedRequests = rejectedCount,
                    CancelledRequests = cancelledCount,
                    RecentRequests = myRequests.OrderByDescending(r => r.CreatedAt).Take(5).ToList()
                };

                var unreadCount = await _notificationService.GetUnreadCountAsync(empNo.Value).ConfigureAwait(false);

                ViewBag.EmployeeNo = empNo;
                ViewBag.Role = HttpContext.Session.GetString("Role");
                ViewBag.UnreadNotificationCount = unreadCount;

                return View(statistics);
            }
            catch (Exception ex)
            {
                // ? FALLBACK: If error occurs (e.g., missing columns), show simplified dashboard
                _logger.LogError(ex, $"Error loading full dashboard for employee {empNo}: {ex.Message}");
                
                try
                {
                    var employee = await _context.Employees
                        .FirstOrDefaultAsync(e => e.EmployeeNo == empNo.Value)
                        .ConfigureAwait(false);

                    if (employee == null)
                    {
                        HttpContext.Session.Clear();
                        return RedirectToAction("Login", "Account");
                    }

                    // Return simplified dashboard with just employee info
                    var simplifiedStats = new EmployeeDashboardViewModel
                    {
                        EmployeeNo = employee.EmployeeNo,
                        EmployeeName = employee.Name,
                        EmployeeEmail = employee.Email,
                        Role = employee.Role,
                        TotalRequests = 0,
                        PendingRequests = 0,
                        ApprovedRequests = 0,
                        RejectedRequests = 0,
                        CancelledRequests = 0,
                        RecentRequests = new List<StationeryRequest>()
                    };

                    ViewBag.EmployeeNo = empNo;
                    ViewBag.Role = employee.Role;
                    ViewBag.ErrorMessage = "Unable to load request details at this time. Please try again later.";
                    ViewBag.UnreadNotificationCount = 0;

                    return View(simplifiedStats);
                }
                catch (Exception fallbackEx)
                {
                    _logger.LogError(fallbackEx, $"Error in fallback dashboard for employee {empNo}");
                    return RedirectToAction("Login", "Account");
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> Requests()
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _requestService.GetRequestsByEmployeeAsync(empNo.Value).ConfigureAwait(false);

            var requestList = requests
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RequestStatusViewModel
                {
                    RequestId = r.RequestId,
                    EmployeeNo = r.EmployeeNo,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    TotalAmount = r.TotalAmount ?? 0,
                    ItemCount = r.RequestItems.Count,
                    Items = r.RequestItems.Select(ri => new RequestItemStatusViewModel
                    {
                        ItemName = ri.Item?.ItemName ?? "Unknown",
                        QuantityRequested = ri.QuantityRequested,
                        UnitPrice = ri.UnitPrice ?? 0,
                        ItemTotal = (ri.UnitPrice ?? 0) * ri.QuantityRequested
                    }).ToList(),
                    ApprovedAt = r.ApprovedAt,
                    WithdrawnAt = r.WithdrawnAt,
                    CancellationRequestedAt = r.CancellationRequestedAt,
                    CancelledAt = r.CancelledAt,
                    RejectionReason = r.RejectionReason,
                    CancellationReason = r.CancellationReason
                }).ToList();

            return View(requestList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateRequest()
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var items = await _context.StationeryItems
                .Where(i => i.IsActive)
                .OrderBy(i => i.ItemName)
                .ToListAsync()
                .ConfigureAwait(false);

            ViewBag.Items = items;
            ViewBag.EmployeeNo = empNo;

            return View(new NewStationeryRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(NewStationeryRequestViewModel model)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var items = await _context.StationeryItems
                    .Where(i => i.IsActive)
                    .OrderBy(i => i.ItemName)
                    .ToListAsync()
                    .ConfigureAwait(false);
                ViewBag.Items = items;
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync().ConfigureAwait(false);

            try
            {
                // ? DETAILED LOGGING: Log the incoming request data
                _logger.LogInformation(
                    $"[CreateRequest] Starting request creation for Employee {empNo}. " +
                    $"ItemId: {model.ItemId}, Quantity: {model.Quantity}, " +
                    $"FromDate: {model.FromDate:yyyy-MM-dd}, ToDate: {model.ToDate:yyyy-MM-dd}");

                // ? VALIDATION 1: Check if employee exists and is active
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeNo == empNo.Value)
                    .ConfigureAwait(false);

                if (employee == null)
                {
                    _logger.LogError($"[CreateRequest] Employee {empNo} not found in database");
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Account");
                }

                if (!employee.IsActive)
                {
                    _logger.LogWarning($"[CreateRequest] Employee {empNo} is inactive. Cannot create request.");
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Account");
                }

                _logger.LogDebug($"[CreateRequest] Employee {empNo} validated: {employee.Name} ({employee.Role})");

                // ? VALIDATION 2: Check if item exists and is available
                var stationeryItem = await _context.StationeryItems
                    .FirstOrDefaultAsync(i => i.ItemId == model.ItemId && i.IsActive)
                    .ConfigureAwait(false);

                if (stationeryItem == null)
                {
                    _logger.LogWarning($"[CreateRequest] Item {model.ItemId} not found or inactive for employee {empNo}");
                    ModelState.AddModelError("ItemId", "Selected item is not available.");
                    var itemsNotAvailable = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsNotAvailable;
                    return View(model);
                }

                _logger.LogDebug($"[CreateRequest] Item validated: {stationeryItem.ItemName} (Available: {stationeryItem.AvailableQuantity})");

                // ? VALIDATION 3: Check requested quantity against stock
                if (model.Quantity <= 0)
                {
                    _logger.LogWarning($"[CreateRequest] Invalid quantity {model.Quantity} for employee {empNo}");
                    ModelState.AddModelError("Quantity", "Quantity must be greater than 0.");
                    var itemsQuantity = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsQuantity;
                    return View(model);
                }

                if (stationeryItem.AvailableQuantity < model.Quantity)
                {
                    _logger.LogWarning(
                        $"[CreateRequest] Insufficient stock for employee {empNo}. " +
                        $"Requested: {model.Quantity}, Available: {stationeryItem.AvailableQuantity} of {stationeryItem.ItemName}");
                    ModelState.AddModelError("Quantity", 
                        $"Only {stationeryItem.AvailableQuantity} units available. You requested {model.Quantity}.");
                    var itemsStock = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsStock;
                    await transaction.RollbackAsync().ConfigureAwait(false);
                    return View(model);
                }

                _logger.LogDebug($"[CreateRequest] Stock validation passed for employee {empNo}");

                // ? VALIDATION 4: Validate dates
                if (model.FromDate > model.ToDate)
                {
                    _logger.LogWarning(
                        $"[CreateRequest] Invalid date range for employee {empNo}. " +
                        $"FromDate: {model.FromDate:yyyy-MM-dd}, ToDate: {model.ToDate:yyyy-MM-dd}");
                    ModelState.AddModelError("", "From date must be before or equal to To date.");
                    var itemsDate = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsDate;
                    await transaction.RollbackAsync().ConfigureAwait(false);
                    return View(model);
                }

                var dateRangeDays = (model.ToDate - model.FromDate).Days;
                if (dateRangeDays > 30)
                {
                    _logger.LogWarning(
                        $"[CreateRequest] Date range exceeds 30 days for employee {empNo}. Range: {dateRangeDays} days");
                    ModelState.AddModelError("", "Date range cannot exceed 30 days.");
                    var itemsDateRange = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsDateRange;
                    await transaction.RollbackAsync().ConfigureAwait(false);
                    return View(model);
                }

                _logger.LogDebug($"[CreateRequest] Date validation passed. Range: {dateRangeDays} days");

                // ? VALIDATION 5: Check spending limit
                decimal totalCost = (stationeryItem.UnitPrice ?? 0) * model.Quantity;

                var roleThreshold = await _context.RoleThresholds
                    .FirstOrDefaultAsync(rt => rt.Role == employee.Role)
                    .ConfigureAwait(false);

                decimal threshold = roleThreshold?.MaxAmount ?? decimal.MaxValue;

                if (totalCost > threshold)
                {
                    _logger.LogWarning(
                        $"[CreateRequest] Spending limit exceeded for employee {empNo} ({employee.Role}). " +
                        $"RequestTotal: ?{totalCost:N2}, Threshold: ?{threshold:N2}");
                    ModelState.AddModelError("", 
                        $"Request total (?{totalCost:N2}) exceeds your role's spending limit (?{threshold:N2}). " +
                        $"Please reduce the quantity or contact your manager.");
                    
                    var itemsThreshold = await _context.StationeryItems
                        .Where(i => i.IsActive)
                        .OrderBy(i => i.ItemName)
                        .ToListAsync()
                        .ConfigureAwait(false);
                    ViewBag.Items = itemsThreshold;
                    model.ExceedsThreshold = true;
                    model.CalculatedTotal = totalCost;
                    model.RoleThreshold = threshold;
                    await transaction.RollbackAsync().ConfigureAwait(false);
                    return View(model);
                }

                _logger.LogDebug($"[CreateRequest] Spending validation passed. Total: ?{totalCost:N2}, Threshold: ?{threshold:N2}");

                // ? CREATE REQUEST: All validations passed
                _logger.LogInformation($"[CreateRequest] All validations passed for employee {empNo}. Creating request...");

                var newRequest = new StationeryRequest
                {
                    EmployeeNo = empNo.Value,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = totalCost
                };

                _context.StationeryRequests.Add(newRequest);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                _logger.LogInformation($"[CreateRequest] Request header created: RequestId {newRequest.RequestId} for employee {empNo}");

                // ? CREATE REQUEST ITEM
                var requestItem = new RequestItem
                {
                    RequestId = newRequest.RequestId,
                    ItemId = model.ItemId,
                    QuantityRequested = model.Quantity,
                    UnitPrice = stationeryItem.UnitPrice
                };

                _context.RequestItems.Add(requestItem);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                _logger.LogInformation($"[CreateRequest] Request item created for RequestId {newRequest.RequestId}");

                // ? COMMIT TRANSACTION
                await transaction.CommitAsync().ConfigureAwait(false);

                // ? SUCCESS LOGGING
                _logger.LogInformation(
                    $"[CreateRequest] ? REQUEST CREATED SUCCESSFULLY for employee {empNo}. " +
                    $"RequestId: {newRequest.RequestId}, Item: {stationeryItem.ItemName}, " +
                    $"Quantity: {model.Quantity}, Total: ?{totalCost:N2}, Role: {employee.Role}, Threshold: ?{threshold:N2}");

                TempData["Success"] = $"Request #{newRequest.RequestId} created successfully!";
                return RedirectToAction("RequestDetail", new { id = newRequest.RequestId });
            }
            catch (DbUpdateException dbEx)
            {
                // ? DATABASE EXCEPTION LOGGING
                _logger.LogError(dbEx,
                    $"[CreateRequest] ? DATABASE ERROR while creating request for employee {empNo}. " +
                    $"DbError: {dbEx.Message}, " +
                    $"InnerException: {dbEx.InnerException?.Message}");
                
                await transaction.RollbackAsync().ConfigureAwait(false);
                
                ModelState.AddModelError("", "Failed to create request due to database error. Please try again.");
                var itemsDbError = await _context.StationeryItems
                    .Where(i => i.IsActive)
                    .OrderBy(i => i.ItemName)
                    .ToListAsync()
                    .ConfigureAwait(false);
                ViewBag.Items = itemsDbError;
                return View(model);
            }
            catch (Exception ex)
            {
                // ? GENERAL EXCEPTION LOGGING WITH FULL DETAILS
                _logger.LogError(ex,
                    $"[CreateRequest] ? UNEXPECTED ERROR while creating request for employee {empNo}. " +
                    $"Error: {ex.Message}, " +
                    $"StackTrace: {ex.StackTrace}, " +
                    $"InnerException: {ex.InnerException?.Message}");
                
                await transaction.RollbackAsync().ConfigureAwait(false);
                
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                var itemsException = await _context.StationeryItems
                    .Where(i => i.IsActive)
                    .OrderBy(i => i.ItemName)
                    .ToListAsync()
                    .ConfigureAwait(false);
                ViewBag.Items = itemsException;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> RequestDetail(int id)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate ownership
            var ownershipCheck = await ValidateRequestOwnershipAsync(id).ConfigureAwait(false);
            if (ownershipCheck != null)
            {
                return ownershipCheck;
            }

            var request = await _requestService.GetRequestByIdAsync(id).ConfigureAwait(false);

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
        public async Task<IActionResult> WithdrawRequest(int requestId)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate ownership
            var ownershipCheck = await ValidateRequestOwnershipAsync(requestId).ConfigureAwait(false);
            if (ownershipCheck != null)
            {
                return ownershipCheck;
            }

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            // Check if request is in Pending status
            if (request.Status != "Pending")
            {
                TempData["Error"] = $"Cannot withdraw this request. Request status is {request.Status}. Only pending requests can be withdrawn.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var withdrawn = await _requestService.WithdrawRequestAsync(requestId).ConfigureAwait(false);

            if (!withdrawn)
            {
                TempData["Error"] = "Failed to withdraw request. Please try again.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            _logger.LogInformation($"Employee {empNo} withdrew request #{requestId}");
            TempData["Success"] = "Request withdrawn successfully.";

            return RedirectToAction("Requests");
        }

        [HttpGet]
        public async Task<IActionResult> RequestCancellation(int requestId)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate ownership
            var ownershipCheck = await ValidateRequestOwnershipAsync(requestId).ConfigureAwait(false);
            if (ownershipCheck != null)
            {
                return ownershipCheck;
            }

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            // Check if request is Approved
            if (request.Status != "Approved")
            {
                TempData["Error"] = "Only approved requests can be cancelled.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            var model = new CancellationRequestViewModel
            {
                RequestId = requestId,
                RequestStatus = request.Status,
                TotalAmount = request.TotalAmount ?? 0,
                CreatedAt = request.CreatedAt,
                ApprovedAt = request.ApprovedAt
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestCancellation(int requestId, string reason)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate ownership
            var ownershipCheck = await ValidateRequestOwnershipAsync(requestId).ConfigureAwait(false);
            if (ownershipCheck != null)
            {
                return ownershipCheck;
            }

            var request = await _requestService.GetRequestByIdAsync(requestId).ConfigureAwait(false);

            // Check if request is Approved
            if (request.Status != "Approved")
            {
                TempData["Error"] = "Only approved requests can be cancelled.";
                return RedirectToAction("RequestDetail", new { id = requestId });
            }

            // Validate reason
            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["Error"] = "Please provide a reason for cancellation.";
                return RedirectToAction("RequestCancellation", new { requestId });
            }

            try
            {
                var cancelled = await _requestService.RequestCancellationAsync(requestId, reason).ConfigureAwait(false);

                if (!cancelled)
                {
                    TempData["Error"] = "Failed to request cancellation. Please try again.";
                    return RedirectToAction("RequestCancellation", new { requestId });
                }

                _logger.LogInformation($"Employee {empNo} requested cancellation for request #{requestId}. Reason: {reason}");
                TempData["Success"] = "Cancellation request submitted. Awaiting approval from your manager.";

                return RedirectToAction("RequestDetail", new { id = requestId });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error requesting cancellation: {ex.Message}");
                TempData["Error"] = "An error occurred. Please try again.";
                return RedirectToAction("RequestCancellation", new { requestId });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Items()
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var items = await _context.StationeryItems
                .Where(i => i.IsActive && i.AvailableQuantity > 0)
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

            ViewBag.EmployeeNo = empNo;

            return View(itemList);
        }

        [HttpGet]
        public IActionResult ManageProfile()
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var empNo = GetCurrentEmployeeNo();
            if (!empNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeNo == empNo.Value)
                    .ConfigureAwait(false);

                if (employee == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                if (string.IsNullOrWhiteSpace(employee.PasswordHash))
                {
                    ModelState.AddModelError("", "Password not set in system.");
                    return View(model);
                }

                bool isValidPassword = false;
                try
                {
                    isValidPassword = BCrypt.Net.BCrypt.Verify(model.OldPassword, employee.PasswordHash);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"BCrypt verification error: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred. Please try again.");
                    return View(model);
                }

                if (!isValidPassword)
                {
                    ModelState.AddModelError(nameof(model.OldPassword), "Old password is incorrect.");
                    return View(model);
                }

                employee.PasswordHash = PasswordHelper.GenerateHash(model.NewPassword);
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                _logger.LogInformation($"Employee {empNo} changed password");
                TempData["Success"] = "Password changed successfully!";

                return RedirectToAction("ManageProfile");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error changing password: {ex.Message}");
                ModelState.AddModelError("", "Failed to change password. Please try again.");
                return View(model);
            }
        }
    }
}
