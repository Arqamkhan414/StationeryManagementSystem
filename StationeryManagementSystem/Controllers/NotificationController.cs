using Microsoft.AspNetCore.Mvc;
using StationeryManagementSystem.Services;
using StationeryManagementSystem.Filters;

namespace StationeryManagementSystem.Controllers
{
    [EmployeeAuthorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUnread()
        {
            var employeeNo = HttpContext.Session.GetInt32("EmployeeNo");
            if (!employeeNo.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var notifications = await _notificationService.GetUnreadNotificationsAsync(employeeNo.Value).ConfigureAwait(false);

            return PartialView("_NotificationsList", notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int notificationId)
        {
            var employeeNo = HttpContext.Session.GetInt32("EmployeeNo");
            if (!employeeNo.HasValue)
            {
                return Json(new { success = false });
            }

            // Verify ownership - notification must belong to current employee
            var notification = await _notificationService.GetUnreadNotificationsAsync(employeeNo.Value).ConfigureAwait(false);
            if (!notification.Any(n => n.NotificationId == notificationId))
            {
                _logger.LogWarning($"Unauthorized attempt to mark notification {notificationId} as read by employee {employeeNo}");
                return Json(new { success = false });
            }

            var result = await _notificationService.MarkAsReadAsync(notificationId).ConfigureAwait(false);
            return Json(new { success = result });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var employeeNo = HttpContext.Session.GetInt32("EmployeeNo");
            if (!employeeNo.HasValue)
            {
                return Json(new { success = false });
            }

            var result = await _notificationService.MarkAllAsReadAsync(employeeNo.Value).ConfigureAwait(false);
            return Json(new { success = result });
        }
    }
}
