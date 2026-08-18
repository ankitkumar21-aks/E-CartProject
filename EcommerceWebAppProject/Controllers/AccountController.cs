using EcommerceWebAppProject.Models;
using EcommerceWebAppProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebAppProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string userName,
            string password)
        {
            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error =
                    "Email and password are required.";

                return View();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == userName &&
                    u.Password == password);

            if (user == null)
            {
                ViewBag.Error =
                    "Invalid email or password.";

                return View();
            }

            HttpContext.Session.SetInt32(
                "UserId",
                user.UserId);

            HttpContext.Session.SetString(
                "UserName",
                user.FullName);

            HttpContext.Session.SetString(
                "RoleName",
                user.RoleName);

            if (user.RoleName == "Admin")
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            return RedirectToAction(
                "Index",
                "Shop");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}