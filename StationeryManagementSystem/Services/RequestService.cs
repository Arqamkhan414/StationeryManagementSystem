using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;

namespace StationeryManagementSystem.Services;

public interface IRequestService
{
    Task<StationeryRequest?> GetRequestByIdAsync(int requestId, CancellationToken cancellationToken = default);

    Task<List<StationeryRequest>> GetPendingRequestsAsync(CancellationToken cancellationToken = default);

    Task<List<StationeryRequest>> GetRequestsByEmployeeAsync(int employeeNo, CancellationToken cancellationToken = default);

    Task<List<StationeryRequest>> GetRequestHistoryAsync(CancellationToken cancellationToken = default);

    Task<bool> ApproveRequestAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default);

    Task<bool> RejectRequestAsync(int requestId, int approverEmployeeNo, string? rejectionReason, CancellationToken cancellationToken = default);

    Task<bool> WithdrawRequestAsync(int requestId, CancellationToken cancellationToken = default);

    Task<bool> RequestCancellationAsync(int requestId, string? reason, CancellationToken cancellationToken = default);

    Task<bool> ApproveCancellationAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default);

    Task<bool> RejectCancellationAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default);
}

public class RequestService : IRequestService
{
    private readonly StationeryDbContext _context;
    private readonly ILogger<RequestService> _logger;
    private readonly INotificationService _notificationService;

    public RequestService(StationeryDbContext context, ILogger<RequestService> logger, INotificationService notificationService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    }

    public async Task<StationeryRequest?> GetRequestByIdAsync(int requestId, CancellationToken cancellationToken = default)
    {
        return await _context.StationeryRequests
            .Include(r => r.Requester)
            .Include(r => r.ApprovedBy)
            .Include(r => r.RequestItems)
                .ThenInclude(ri => ri.Item)
            .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<StationeryRequest>> GetPendingRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.StationeryRequests
            .Where(r => r.Status == "Pending")
            .Include(r => r.Requester)
            .Include(r => r.RequestItems)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<StationeryRequest>> GetRequestsByEmployeeAsync(int employeeNo, CancellationToken cancellationToken = default)
    {
        try
        {
            // Try to get requests with all includes
            return await _context.StationeryRequests
                .Where(r => r.EmployeeNo == employeeNo)
                .Include(r => r.RequestItems)
                    .ThenInclude(ri => ri.Item)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex.Message.Contains("Invalid column"))
        {
            // ? FALLBACK: If columns are missing, get basic data
            _logger.LogWarning($"Missing columns detected in GetRequestsByEmployeeAsync: {ex.Message}. Using fallback query.");
            
            try
            {
                return await _context.StationeryRequests
                    .Where(r => r.EmployeeNo == employeeNo)
                    .Select(r => new StationeryRequest
                    {
                        RequestId = r.RequestId,
                        EmployeeNo = r.EmployeeNo,
                        Status = r.Status,
                        RejectionReason = r.RejectionReason,
                        ApprovedAt = r.ApprovedAt,
                        ApprovedByEmployeeNo = r.ApprovedByEmployeeNo,
                        TotalAmount = r.TotalAmount,
                        CreatedAt = r.CreatedAt,
                        // Skip columns that might not exist
                        Requester = r.Requester
                    })
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync(cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception fallbackEx)
            {
                _logger.LogError(fallbackEx, $"Error in fallback query for employee {employeeNo}");
                return new List<StationeryRequest>(); // Return empty list instead of crashing
            }
        }
    }

    public async Task<List<StationeryRequest>> GetRequestHistoryAsync(CancellationToken cancellationToken = default)
    {
        return await _context.StationeryRequests
            .Where(r => r.Status == "Approved" || r.Status == "Rejected")
            .Include(r => r.Requester)
            .Include(r => r.RequestItems)
                .ThenInclude(ri => ri.Item)
            .OrderByDescending(r => r.ApprovedAt ?? r.CreatedAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> ApproveRequestAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .Include(r => r.RequestItems)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                return false;
            }

            // Check stock availability for all items
            foreach (var requestItem in request.RequestItems)
            {
                var item = await _context.StationeryItems
                    .FirstOrDefaultAsync(i => i.ItemId == requestItem.ItemId, cancellationToken)
                    .ConfigureAwait(false);

                if (item == null || item.AvailableQuantity < requestItem.QuantityRequested)
                {
                    _logger.LogWarning($"Insufficient stock for item {requestItem.ItemId}. Required: {requestItem.QuantityRequested}, Available: {item?.AvailableQuantity ?? 0}");
                    await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                    return false;
                }
            }

            // Deduct quantities from all items
            foreach (var requestItem in request.RequestItems)
            {
                var item = await _context.StationeryItems
                    .FirstOrDefaultAsync(i => i.ItemId == requestItem.ItemId, cancellationToken)
                    .ConfigureAwait(false);

                if (item != null)
                {
                    item.AvailableQuantity -= requestItem.QuantityRequested;
                    _context.StationeryItems.Update(item);
                }
            }

            // Update request status
            request.Status = "Approved";
            request.ApprovedByEmployeeNo = approverEmployeeNo;
            request.ApprovedAt = DateTime.UtcNow;
            _context.StationeryRequests.Update(request);

            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            // Notify employee
            await _notificationService.CreateNotificationAsync(
                request.EmployeeNo,
                $"Your request #{requestId} has been approved.",
                cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} approved by employee {approverEmployeeNo}. Quantities deducted.");
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError($"Error approving request {requestId}: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RejectRequestAsync(int requestId, int approverEmployeeNo, string? rejectionReason, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .Include(r => r.RequestItems)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                _logger.LogError($"Request {requestId} not found.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Request {requestId} not found.");
            }

            // Only Pending requests can be rejected
            if (request.Status != "Pending")
            {
                _logger.LogWarning($"Cannot reject request {requestId}. Current status: {request.Status}. Only Pending requests can be rejected.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return false;
            }

            // NOTE: Pending requests have NOT had quantities deducted yet (deduction happens on Approve)
            // So we do NOT restore quantities for rejection of Pending requests

            request.Status = "Rejected";
            request.ApprovedByEmployeeNo = approverEmployeeNo;
            request.ApprovedAt = DateTime.UtcNow;
            request.RejectionReason = rejectionReason;

            // Explicitly mark as modified
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} rejected by employee {approverEmployeeNo}. Status: {request.Status}, RejectionReason: {rejectionReason}");

            // Notify employee
            await _notificationService.CreateNotificationAsync(
                request.EmployeeNo,
                $"Your request #{requestId} has been rejected. Reason: {rejectionReason}",
                cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError(ex, $"Error rejecting request {requestId}: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> WithdrawRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .Include(r => r.RequestItems)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                _logger.LogError($"Request {requestId} not found.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Request {requestId} not found.");
            }

            // Only Pending requests can be withdrawn
            if (request.Status != "Pending")
            {
                _logger.LogWarning($"Cannot withdraw request {requestId}. Current status: {request.Status}. Only Pending requests can be withdrawn.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return false;
            }

            // NOTE: Pending requests have NOT had quantities deducted yet (deduction happens on Approve)
            // So we do NOT restore quantities when withdrawing Pending requests

            // Update request status to Withdrawn and save timestamp
            request.Status = "Withdrawn";
            request.WithdrawnAt = DateTime.UtcNow;

            // Explicitly mark as modified
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} withdrawn. Status: {request.Status}, WithdrawnAt: {request.WithdrawnAt}");

            // Notify employee
            await _notificationService.CreateNotificationAsync(
                request.EmployeeNo,
                $"You have withdrawn request #{requestId}.",
                cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError(ex, $"Error withdrawing request {requestId}: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> RequestCancellationAsync(int requestId, string? reason, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                _logger.LogError($"Request {requestId} not found.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Request {requestId} not found.");
            }

            // Only approved requests can be cancelled
            if (request.Status != "Approved")
            {
                _logger.LogWarning($"Cannot request cancellation for request {requestId}. Current status: {request.Status}. Only Approved requests can be cancelled.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return false;
            }

            // Update to CancelRequested status
            request.Status = "CancelRequested";
            request.CancellationRequestedAt = DateTime.UtcNow;
            request.CancellationReason = reason;

            // Explicitly mark as modified
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} cancellation requested. Status: {request.Status}, CancellationReason: {reason}, CancellationRequestedAt: {request.CancellationRequestedAt}");
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError(ex, $"Error requesting cancellation for request {requestId}: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> ApproveCancellationAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .Include(r => r.RequestItems)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                _logger.LogError($"Request {requestId} not found.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Request {requestId} not found.");
            }

            // Only CancelRequested can be approved for cancellation
            if (request.Status != "CancelRequested")
            {
                _logger.LogWarning($"Cannot approve cancellation for request {requestId}. Current status: {request.Status}.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return false;
            }

            // Update to Cancelled status
            request.Status = "Cancelled";
            request.CancelledAt = DateTime.UtcNow;
            request.CancelledByEmployeeNo = approverEmployeeNo;

            // Restore stock if previously approved
            if (request.ApprovedByEmployeeNo.HasValue)
            {
                foreach (var requestItem in request.RequestItems)
                {
                    var item = await _context.StationeryItems
                        .FirstOrDefaultAsync(i => i.ItemId == requestItem.ItemId, cancellationToken)
                        .ConfigureAwait(false);

                    if (item != null)
                    {
                        item.AvailableQuantity += requestItem.QuantityRequested;
                        _context.Entry(item).State = EntityState.Modified;
                    }
                }
            }

            // Explicitly mark request as modified
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} cancellation approved by employee {approverEmployeeNo}. Status: {request.Status}, CancelledAt: {request.CancelledAt}, CancelledByEmployeeNo: {approverEmployeeNo}");

            // Notify employee
            await _notificationService.CreateNotificationAsync(
                request.EmployeeNo,
                $"Your cancellation request for request #{requestId} has been approved.",
                cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError(ex, $"Error approving cancellation for request {requestId}: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> RejectCancellationAsync(int requestId, int approverEmployeeNo, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            var request = await _context.StationeryRequests
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken)
                .ConfigureAwait(false);

            if (request == null)
            {
                _logger.LogError($"Request {requestId} not found.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException($"Request {requestId} not found.");
            }

            // Only CancelRequested can be rejected
            if (request.Status != "CancelRequested")
            {
                _logger.LogWarning($"Cannot reject cancellation for request {requestId}. Current status: {request.Status}.");
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return false;
            }

            // Revert to Approved status
            request.Status = "Approved";
            request.CancellationRequestedAt = null;
            request.CancellationReason = null;

            // Explicitly mark as modified
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation($"Request {requestId} cancellation rejected by employee {approverEmployeeNo}. Status reverted to: {request.Status}");
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogError(ex, $"Error rejecting cancellation for request {requestId}: {ex.Message}");
            throw;
        }
    }
}
