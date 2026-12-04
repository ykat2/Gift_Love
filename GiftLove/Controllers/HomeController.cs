using GiftLove.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GiftLove.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("HomePage");
        }

        public IActionResult HomePage()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LogInPage()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LogInPage(string Email, string Password)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Error = "Please enter your email and password.";
                return View();
            }

            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == Email && u.Password == Password);

            if (existingUser == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            TempData["Message"] = $"Welcome back, {existingUser.Name}!";
            return RedirectToAction(nameof(HomePage));
        }

        [HttpGet]
        public IActionResult SignUpPage()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUpPage(User user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please check your inputs and try again.";
                return View(user);
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Message"] = "Account created! Please log in.";
            return RedirectToAction(nameof(LogInPage));
        }

        // RETRIEVE + SEARCH
        [HttpGet]
        public IActionResult UsersList(string? searchTerm)
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                users = users.Where(u =>
                    u.Name.Contains(searchTerm) ||
                    u.Email.Contains(searchTerm));
            }

            ViewBag.SearchTerm = searchTerm;
            return View(users.ToList());
        }

        // UPDATE - GET
        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            _context.Users.Update(user);
            _context.SaveChanges();

            TempData["Message"] = "User updated successfully.";
            return RedirectToAction(nameof(UsersList));
        }

        // DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Message"] = "User deleted successfully.";
            }

            return RedirectToAction(nameof(UsersList));
        }

        public IActionResult AboutUsPage()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
