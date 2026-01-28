using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StationeryManagementSystem.Services;

public interface INotificationService
{
    Task<bool> CreateNotificationAsync(int userEmployeeNo, string message, CancellationToken cancellationToken = default);
    Task<List<Notification>> GetUnreadNotificationsAsync(int userEmployeeNo, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(int userEmployeeNo, CancellationToken cancellationToken = default);
    Task<bool> MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task<bool> MarkAllAsReadAsync(int userEmployeeNo, CancellationToken cancellationToken = default);
}

public class NotificationService : INotificationService
{
    private readonly StationeryDbContext _context;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(StationeryDbContext context, ILogger<NotificationService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> CreateNotificationAsync(int userEmployeeNo, string message, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.LogWarning("Cannot create notification with empty message");
                return false;
            }

            var notification = new Notification
            {
                EmployeeNo = userEmployeeNo,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Notification created for user {userEmployeeNo}: {message}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating notification: {ex.Message}");
            return false;
        }
    }

    public async Task<List<Notification>> GetUnreadNotificationsAsync(int userEmployeeNo, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Notifications
                .Where(n => n.EmployeeNo == userEmployeeNo && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving unread notifications: {ex.Message}");
            return new List<Notification>();
        }
    }

    public async Task<int> GetUnreadCountAsync(int userEmployeeNo, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Notifications
                .CountAsync(n => n.EmployeeNo == userEmployeeNo && !n.IsRead, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting unread count: {ex.Message}");
            return 0;
        }
    }

    public async Task<bool> MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        try
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId, cancellationToken)
                .ConfigureAwait(false);

            if (notification == null)
            {
                _logger.LogWarning($"Notification {notificationId} not found");
                return false;
            }

            notification.IsRead = true;
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error marking notification as read: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> MarkAllAsReadAsync(int userEmployeeNo, CancellationToken cancellationToken = default)
    {
        try
        {
            var unreadNotifications = await _context.Notifications
                .Where(n => n.EmployeeNo == userEmployeeNo && !n.IsRead)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (unreadNotifications.Count == 0)
            {
                return true;
            }

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
            }

            _context.Notifications.UpdateRange(unreadNotifications);
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error marking all notifications as read: {ex.Message}");
            return false;
        }
    }
}
