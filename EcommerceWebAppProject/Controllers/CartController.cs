
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Extensions;
using EcommerceWebAppProject.Filters;
using EcommerceWebAppProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    [SessionAuthorize]
    public class CartController : Controller
    {
        private const string CartKey = "Cart";

        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cart = GetCart();

            return View(cart);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int productId,
            int quantity = 1)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == productId &&
                    p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            if (product.StockQuantity <= 0)
            {
                TempData["Error"] =
                    "This product is out of stock.";

                return RedirectToAction(
                    "Details",
                    "Shop",
                    new { id = productId });
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (existingItem != null)
            {
                if (existingItem.Quantity + quantity >
                    product.StockQuantity)
                {
                    TempData["Error"] =
                        "Requested quantity is not available.";

                    return RedirectToAction(nameof(Index));
                }

                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl,
                    StockQuantity = product.StockQuantity
                });
            }

            SaveCart(cart);

            TempData["Success"] =
                "Product added to cart.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Increase
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Increase(
            int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (item == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == productId &&
                    p.IsActive);

            if (product == null)
            {
                cart.Remove(item);
                SaveCart(cart);

                return RedirectToAction(nameof(Index));
            }

            if (item.Quantity >= product.StockQuantity)
            {
                TempData["Error"] =
                    "You cannot add more than available stock.";

                return RedirectToAction(nameof(Index));
            }

            item.Quantity++;

            item.StockQuantity =
                product.StockQuantity;

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Decrease
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);

            TempData["Success"] =
                "Product removed from cart.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);

            TempData["Success"] =
                "Cart cleared.";

            return RedirectToAction(nameof(Index));
        }

        private List<CartItem> GetCart()
        {
            return HttpContext.Session
                       .GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObject(
                CartKey,
                cart);
        }
    }
}