using EcommerceStore.Data;
using EcommerceStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Entire Admin area is locked to the Admin role
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync(p => p.IsActive);
            ViewBag.TotalCategories = await _context.Categories.CountAsync(c => c.IsActive);
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.GrandTotal) ?? 0m;
            ViewBag.PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
            ViewBag.LowStockProducts = await _context.Products.CountAsync(p => p.IsActive && p.StockQuantity <= 5);

            // Last 7 days sales trend for the dashboard chart
            var startDate = DateTime.UtcNow.Date.AddDays(-6);
            var rawSales = await _context.Orders
                .Where(o => o.OrderDate.Date >= startDate && o.Status != OrderStatus.Cancelled)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(o => o.GrandTotal) })
                .ToListAsync();

            var labels = new List<string>();
            var data = new List<decimal>();
            for (var d = startDate; d <= DateTime.UtcNow.Date; d = d.AddDays(1))
            {
                labels.Add(d.ToString("MMM dd"));
                data.Add(rawSales.FirstOrDefault(r => r.Date == d)?.Total ?? 0m);
            }
            ViewBag.ChartLabels = labels;
            ViewBag.ChartData = data;

            ViewBag.RecentOrders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
