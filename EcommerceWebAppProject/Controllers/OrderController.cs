
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECartSystem.Controllers
{
    [SessionAuthorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CUSTOMER
        // GET: /Orders/MyOrders
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userId =
                HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var orders = await _context.Orders
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();

            return View(orders);
        }

        // CUSTOMER
        // GET: /Orders/MyOrderDetails/5
        [HttpGet]
        public async Task<IActionResult> MyOrderDetails(
            int id)
        {
            var userId =
                HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.OrderId == id &&
                    o.UserId == userId.Value);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // ADMIN
        // GET: /Orders/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var orders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();

            return View(orders);
        }

        // ADMIN
        // GET: /Orders/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(
            int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // ADMIN
        // POST: /Orders/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int orderId,
            string status)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var validStatuses = new[]
            {
                "Pending",
                "Confirmed",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            if (!validStatuses.Contains(status))
            {
                TempData["Error"] =
                    "Invalid order status.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = orderId });
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId);

            if (order == null)
            {
                return NotFound();
            }

            order.OrderStatus = status;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Order #{orderId} status changed to {status}.";

            return RedirectToAction(
                nameof(Details),
                new { id = orderId });
        }

        private bool IsAdmin()
        {
            return HttpContext.Session
                       .GetString("RoleName") == "Admin";
        }
    }
}