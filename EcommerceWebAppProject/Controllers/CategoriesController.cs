
using EcommerceWebAppProject.Data;
using EcommerceWebAppProject.Filters;
using EcommerceWebAppProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    [SessionRoleAuthorize("Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Categories
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.CategoryName.Contains(search) ||
                    (c.Description != null &&
                     c.Description.Contains(search)));
            }

            ViewBag.Search = search;

            var categories = await query
                .OrderByDescending(c => c.CategoryId)
                .ToListAsync();

            return View(categories);
        }

        // GET: Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            bool exists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryName.ToLower() ==
                    category.CategoryName.ToLower());

            if (exists)
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "Category already exists.");

                return View(category);
            }

            category.CreatedDate = DateTime.Now;
            category.IsActive = true;

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Category added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Categories/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            bool exists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryId != category.CategoryId &&
                    c.CategoryName.ToLower() ==
                    category.CategoryName.ToLower());

            if (exists)
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "Category already exists.");

                return View(category);
            }

            try
            {
                _context.Update(category);
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Category updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(category.CategoryId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            if (category.Products.Any())
            {
                TempData["Error"] =
                    "This category contains products and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Category deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories
                .Any(e => e.CategoryId == id);
        }
    }
}