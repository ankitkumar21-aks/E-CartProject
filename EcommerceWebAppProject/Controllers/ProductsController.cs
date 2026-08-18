using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Filters;
using EcommerceWebAppProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    [SessionRoleAuthorize("Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Products
        public async Task<IActionResult> Index(
            string? search,
            int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(search) ||
                    (p.Description != null &&
                     p.Description.Contains(search)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            ViewBag.Categories =
                new SelectList(
                    await _context.Categories
                        .Where(c => c.IsActive)
                        .OrderBy(c => c.CategoryName)
                        .ToListAsync(),
                    "CategoryId",
                    "CategoryName",
                    categoryId);

            var products = await query
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            return View(products);
        }

        // GET: Products/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Product product,
            IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories(product.CategoryId);
                return View(product);
            }

            var categoryExists =
                await _context.Categories.AnyAsync(c =>
                    c.CategoryId == product.CategoryId &&
                    c.IsActive);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a valid category.");

                await LoadCategories(product.CategoryId);

                return View(product);
            }

            // Upload image
            if (imageFile != null &&
                imageFile.Length > 0)
            {
                var imageUrl =
                    await SaveImageAsync(imageFile);

                if (imageUrl == null)
                {
                    await LoadCategories(product.CategoryId);
                    return View(product);
                }

                product.ImageUrl = imageUrl;
            }

            product.CreatedDate = DateTime.Now;

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Product added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            await LoadCategories(product.CategoryId);

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Product product,
            IFormFile? imageFile)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories(product.CategoryId);
                return View(product);
            }

            var categoryExists =
                await _context.Categories.AnyAsync(c =>
                    c.CategoryId == product.CategoryId &&
                    c.IsActive);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a valid category.");

                await LoadCategories(product.CategoryId);

                return View(product);
            }

            var existingProduct =
                await _context.Products
                    .FirstOrDefaultAsync(p =>
                        p.ProductId == id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.ProductName =
                product.ProductName;

            existingProduct.Description =
                product.Description;

            existingProduct.Price =
                product.Price;

            existingProduct.StockQuantity =
                product.StockQuantity;

            existingProduct.IsActive =
                product.IsActive;

            existingProduct.CategoryId =
                product.CategoryId;

            // Replace image only when a new image is uploaded
            if (imageFile != null &&
                imageFile.Length > 0)
            {
                var oldImage =
                    existingProduct.ImageUrl;

                var newImage =
                    await SaveImageAsync(imageFile);

                if (newImage == null)
                {
                    await LoadCategories(product.CategoryId);
                    return View(product);
                }

                existingProduct.ImageUrl = newImage;

                DeleteImage(oldImage);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Product updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Details/5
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
                    p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            bool hasOrders =
                await _context.OrderDetails
                    .AnyAsync(od =>
                        od.ProductId == id);

            if (hasOrders)
            {
                TempData["Error"] =
                    "This product is already used in an order and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            // Delete product image
            DeleteImage(product.ImageUrl);

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Save uploaded image
        private async Task<string?> SaveImageAsync(
            IFormFile imageFile)
        {
            const long maxFileSize = 5 * 1024 * 1024;

            if (imageFile.Length > maxFileSize)
            {
                ModelState.AddModelError(
                    "imageFile",
                    "Image size cannot exceed 5 MB.");

                return null;
            }

            var allowedExtensions =
                new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension =
                Path.GetExtension(imageFile.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "imageFile",
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");

                return null;
            }

            var uploadFolder =
                Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "products");

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileName =
                $"{Guid.NewGuid():N}{extension}";

            var filePath =
                Path.Combine(
                    uploadFolder,
                    fileName);

            using (var stream =
                   new FileStream(
                       filePath,
                       FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/products/{fileName}";
        }

        // Delete image from wwwroot
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            var fileName =
                Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            var filePath =
                Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "products",
                    fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        private async Task LoadCategories(
            int? selectedId = null)
        {
            var categories =
                await _context.Categories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();

            ViewBag.Categories =
                new SelectList(
                    categories,
                    "CategoryId",
                    "CategoryName",
                    selectedId);
        }
    }
}