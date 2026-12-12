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

        public IActionResult SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookies has been set.");
        }

        private void SyncCookiesAndSession()
        {
            var sessionUserName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(sessionUserName))
            {
                sessionUserName = "guest";
                HttpContext.Session.SetString("UserName", sessionUserName);
            }

            SetCookies("userName", sessionUserName);
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());

            ViewBag.sessionUserName = sessionUserName;
            ViewBag.SessionId = HttpContext.Session.Id;
            ViewBag.sessionUserEmail = HttpContext.Session.GetString("UserEmail") ?? "guest";
            ViewBag.Cookies = Request.Cookies.ToDictionary(c => c.Key, c => c.Value);
        }

        // check if the logged in user is admin
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }


        public IActionResult Index()
        {
            return RedirectToAction("HomePage");
        }

        public IActionResult HomePage()
        {
            SyncCookiesAndSession();

            ViewBag.IsAdmin = HttpContext.Session.GetString("UserRole") == "Admin";

            return View();
        }

        // delete session and back to home page
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(HomePage));
        }

        [HttpGet]
        public IActionResult LogInPage()
        {
            SyncCookiesAndSession();
            // read email from cookie
            ViewBag.rememberedEmail = Request.Cookies["RememberedEmail"];
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LogInPage(string Email, string Password, string RememberMe)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Error = "Please enter your email and password.";
                SyncCookiesAndSession();
                ViewBag.rememberedEmail = Request.Cookies["RememberedEmail"];
                return View();
            }

            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == Email && u.Password == Password);

            if (existingUser == null)
            {
                ViewBag.Error = "Invalid email or password.";
                SyncCookiesAndSession();
                ViewBag.rememberedEmail = Request.Cookies["RememberedEmail"];
                return View();
            }

            // save user in session
            HttpContext.Session.SetString("UserId", existingUser.Id.ToString());
            HttpContext.Session.SetString("UserName", existingUser.Name);
            HttpContext.Session.SetString("UserEmail", existingUser.Email);


            string role = existingUser.Email.Equals("admin@giftlove.com", StringComparison.OrdinalIgnoreCase)
            ? "Admin"
            : "User";
            HttpContext.Session.SetString("UserRole", role);


            // update cookies upon login
            SetCookies("userName", existingUser.Name);
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());

            // save email in cookie if remember me is checked
            if (RememberMe == "true")
            {
                SetCookies("RememberedEmail", existingUser.Email);
            }
            else
            {
                // delete old cookie if user did not check the box
                Response.Cookies.Delete("RememberedEmail");
            }

            TempData["Message"] = $"Login successful! Welcome back, {existingUser.Name}";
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

            // this checks if email already exists
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ViewBag.Error = "This email is already registered.";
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
            if (!IsAdmin())
            {
                TempData["Message"] = "Access denied. Page admins only, please log in.";
                return RedirectToAction(nameof(LogInPage));
            }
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
            if (!IsAdmin())
            {
                return RedirectToAction(nameof(LogInPage));
            }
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
            if (!IsAdmin())
            {
                return RedirectToAction(nameof(LogInPage));
            }
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            // check if email is used by another user
            if (_context.Users.Any(u => u.Email == user.Email && u.Id != user.Id))
            {
                ViewBag.Error = "This email is already used by another user.";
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
            if (!IsAdmin())
            {
                return RedirectToAction(nameof(LogInPage));
            }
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
