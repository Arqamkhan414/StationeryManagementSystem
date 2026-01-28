using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Models.ViewModels;
using StationeryManagementSystem.Filters;

namespace StationeryManagementSystem.Controllers
{
    [AdminAuthorize]
    public class ReportsController : Controller
    {
        private readonly StationeryDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(StationeryDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var approvedRequests = await _context.StationeryRequests
                    .Where(r => r.Status == "Approved")
                    .Include(r => r.RequestItems)
                        .ThenInclude(ri => ri.Item)
                    .ToListAsync();

                var itemWiseCostReport = new List<ItemWiseCostReportViewModel>();
                var totalCost = 0m;

                var itemGroups = approvedRequests
                    .SelectMany(r => r.RequestItems)
                    .GroupBy(ri => ri.Item?.ItemName ?? "Unknown");

                foreach (var group in itemGroups)
                {
                    var itemCost = group.Sum(ri => (ri.UnitPrice ?? 0) * ri.QuantityRequested);
                    totalCost += itemCost;

                    itemWiseCostReport.Add(new ItemWiseCostReportViewModel
                    {
                        ItemName = group.Key,
                        TotalQuantity = group.Sum(ri => ri.QuantityRequested),
                        TotalCost = itemCost,
                        UnitPrice = group.First().UnitPrice ?? 0,
                        PercentageOfTotal = 0m
                    });
                }

                if (totalCost > 0)
                {
                    foreach (var item in itemWiseCostReport)
                    {
                        item.PercentageOfTotal = (item.TotalCost / totalCost) * 100;
                    }
                }

                itemWiseCostReport = itemWiseCostReport.OrderByDescending(x => x.TotalCost).ToList();

                var viewModel = new ReportsDashboardViewModel
                {
                    ItemWiseCostReport = itemWiseCostReport,
                    TotalCost = totalCost,
                    TotalApprovedRequests = approvedRequests.Count,
                    TotalItems = itemWiseCostReport.Count,
                    GeneratedDate = DateTime.UtcNow
                };

                _logger.LogInformation($"Reports dashboard generated for admin {HttpContext.Session.GetInt32("EmployeeNo")}");

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating reports dashboard: {ex.Message}");
                TempData["Error"] = "Failed to generate reports. Please try again.";
                return RedirectToAction("Index", "Admin");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ItemWiseCostReport()
        {
            try
            {
                var approvedRequests = await _context.StationeryRequests
                    .Where(r => r.Status == "Approved")
                    .Include(r => r.RequestItems)
                        .ThenInclude(ri => ri.Item)
                    .ToListAsync();

                var itemWiseCostReport = new List<ItemWiseCostReportViewModel>();
                var totalCost = 0m;

                var itemGroups = approvedRequests
                    .SelectMany(r => r.RequestItems)
                    .GroupBy(ri => ri.Item?.ItemName ?? "Unknown");

                foreach (var group in itemGroups)
                {
                    var itemCost = group.Sum(ri => (ri.UnitPrice ?? 0) * ri.QuantityRequested);
                    totalCost += itemCost;

                    itemWiseCostReport.Add(new ItemWiseCostReportViewModel
                    {
                        ItemName = group.Key,
                        TotalQuantity = group.Sum(ri => ri.QuantityRequested),
                        TotalCost = itemCost,
                        UnitPrice = group.First().UnitPrice ?? 0,
                        PercentageOfTotal = 0m
                    });
                }

                if (totalCost > 0)
                {
                    foreach (var item in itemWiseCostReport)
                    {
                        item.PercentageOfTotal = (item.TotalCost / totalCost) * 100;
                    }
                }

                itemWiseCostReport = itemWiseCostReport.OrderByDescending(x => x.TotalCost).ToList();

                ViewBag.TotalCost = totalCost;

                _logger.LogInformation($"Item-wise cost report generated for admin {HttpContext.Session.GetInt32("EmployeeNo")}");

                return View(itemWiseCostReport);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating item-wise cost report: {ex.Message}");
                TempData["Error"] = "Failed to generate report. Please try again.";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CostSummary()
        {
            try
            {
                var approvedRequests = await _context.StationeryRequests
                    .Where(r => r.Status == "Approved")
                    .Include(r => r.RequestItems)
                        .ThenInclude(ri => ri.Item)
                    .ToListAsync();

                var totalCost = approvedRequests
                    .SelectMany(r => r.RequestItems)
                    .Sum(ri => (ri.UnitPrice ?? 0) * ri.QuantityRequested);

                var totalQuantity = approvedRequests
                    .SelectMany(r => r.RequestItems)
                    .Sum(ri => ri.QuantityRequested);

                var totalItems = approvedRequests
                    .SelectMany(r => r.RequestItems)
                    .Select(ri => ri.Item?.ItemId)
                    .Distinct()
                    .Count();

                var viewModel = new CostSummaryViewModel
                {
                    TotalCost = totalCost,
                    TotalQuantity = totalQuantity,
                    TotalItems = totalItems,
                    TotalApprovedRequests = approvedRequests.Count,
                    AverageCostPerItem = totalItems > 0 ? totalCost / totalItems : 0,
                    GeneratedDate = DateTime.UtcNow
                };

                _logger.LogInformation($"Cost summary report generated for admin {HttpContext.Session.GetInt32("EmployeeNo")}");

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating cost summary: {ex.Message}");
                TempData["Error"] = "Failed to generate summary. Please try again.";
                return RedirectToAction("Dashboard");
            }
        }
    }
}
