
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECartSystem.Controllers
{
    [SessionAuthorize]
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Shop
        public async Task<IActionResult> Index(
     string? search,
     int? categoryId,
     decimal? minPrice,
     decimal? maxPrice,
     int page = 1)
        {
            const int pageSize = 8;

            if (page < 1)
            {
                page = 1;
            }

            var query = _context.Products
                .Include(p => p.Category)
                .Where(p =>
                    p.IsActive &&
                    p.StockQuantity > 0)
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(search) ||
                    (p.Description != null &&
                     p.Description.Contains(search)));
            }

            // Category
            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            // Minimum price
            if (minPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Price >= minPrice.Value);
            }

            // Maximum price
            if (maxPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Price <= maxPrice.Value);
            }

            var totalProducts = await query.CountAsync();

            var totalPages =
                (int)Math.Ceiling(
                    totalProducts / (double)pageSize);

            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            var products = await query
                .OrderByDescending(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalProducts = totalProducts;

            ViewBag.Categories =
                await _context.Categories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();

            return View(products);
        }
        // GET: /Shop/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id &&
                    p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}