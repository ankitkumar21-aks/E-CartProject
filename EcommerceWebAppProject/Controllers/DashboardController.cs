using EcommerceWebAppProject.Models.ViewModels;
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    [SessionAuthorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("RoleName")
                != "Admin")
            {
                return Forbid();
            }

            var model = new DashboardViewModel
            {
                TotalProducts =
                    await _context.Products.CountAsync(),

                TotalOrders =
                    await _context.Orders.CountAsync(),

                TotalCustomers =
                    await _context.Users.CountAsync(
                        u => u.RoleName == "Customer"),

                TotalRevenue =
                    await _context.Orders
                        .Where(o =>
                            o.OrderStatus != "Cancelled")
                        .SumAsync(o =>
                            (decimal?)o.TotalAmount) ?? 0,

                PendingOrders =
                    await _context.Orders.CountAsync(
                        o => o.OrderStatus == "Pending"),

                DeliveredOrders =
                    await _context.Orders.CountAsync(
                        o => o.OrderStatus == "Delivered"),

                RecentOrders =
                    await _context.Orders
                        .Include(o => o.User)
                        .OrderByDescending(o =>
                            o.OrderDate)
                        .Take(10)
                        .AsNoTracking()
                        .ToListAsync(),

                LowStockProducts =
                    await _context.Products
                        .Include(p => p.Category)
                        .Where(p =>
                            p.IsActive &&
                            p.StockQuantity <= 5)
                        .OrderBy(p =>
                            p.StockQuantity)
                        .Take(10)
                        .AsNoTracking()
                        .ToListAsync()
            };

            return View(model);
        }
    }
}