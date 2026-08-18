
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Extensions;
using EcommerceWebAppProject.Filters;
using EcommerceWebAppProject.Models;
using EcommerceWebAppProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    [SessionAuthorize]
    public class CheckOutController : Controller
    {
        private const string CartKey = "Cart";

        private readonly ApplicationDbContext _context;

        public CheckOutController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Checkout
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty.";

                return RedirectToAction(
                    "Index",
                    "Shop");
            }

            var userId =
                HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.UserId == userId.Value);

            if (user == null)
            {
                return NotFound();
            }

            var model = new CheckoutViewModel
            {
                CartItems = cart,

                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Address = user.Address ?? string.Empty,
                City = user.City ?? string.Empty,
                State = user.State ?? string.Empty,
                Pincode = user.Pincode ?? string.Empty
            };

            return View(model);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(
            CheckoutViewModel model)
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["Error"] =
                    "Your cart is empty.";

                return RedirectToAction(
                    "Index",
                    "Shop");
            }

            model.CartItems = cart;

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var userId =
                HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Re-read products from database.
            var productIds = cart
                .Select(x => x.ProductId)
                .ToList();

            var products = await _context.Products
                .Where(p =>
                    productIds.Contains(p.ProductId) &&
                    p.IsActive)
                .ToListAsync();

            // Validate stock before creating order.
            foreach (var cartItem in cart)
            {
                var product = products.FirstOrDefault(
                    p => p.ProductId == cartItem.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError(
                        "",
                        $"{cartItem.ProductName} is no longer available.");

                    continue;
                }

                if (cartItem.Quantity > product.StockQuantity)
                {
                    ModelState.AddModelError(
                        "",
                        $"Only {product.StockQuantity} unit(s) of " +
                        $"{product.ProductName} are available.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            decimal subtotal = 0;

            foreach (var cartItem in cart)
            {
                var product = products.First(
                    p => p.ProductId == cartItem.ProductId);

                subtotal +=
                    product.Price * cartItem.Quantity;
            }

            decimal shipping =
                subtotal >= 500 ? 0 : 50;

            decimal grandTotal =
                subtotal + shipping;

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    UserId = userId.Value,
                    OrderDate = DateTime.Now,
                    OrderStatus = "Pending",
                    TotalAmount = grandTotal,

                    FullName = model.FullName,
                    Address = model.Address,
                    City = model.City,
                    State = model.State,
                    Pincode = model.Pincode,
                    PhoneNumber = model.PhoneNumber
                };

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                foreach (var cartItem in cart)
                {
                    var product = products.First(
                        p => p.ProductId == cartItem.ProductId);

                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = product.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = product.Price
                    };

                    _context.OrderDetails.Add(orderDetail);

                    product.StockQuantity -=
                        cartItem.Quantity;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Clear cart only after successful order.
                HttpContext.Session.Remove(CartKey);

                return RedirectToAction(
                    nameof(Success),
                    new { id = order.OrderId });
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Unable to place the order. Please try again.");

                return View("Index", model);
            }
        }

        // GET: /Checkout/Success/5
        [HttpGet]
        public async Task<IActionResult> Success(int id)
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

        private List<CartItem> GetCart()
        {
            return HttpContext.Session
                       .GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();
        }
    }
}