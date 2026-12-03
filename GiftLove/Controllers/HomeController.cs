using GiftLove.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GiftLove.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("HomePage");
        }

        public IActionResult HomePage()
        {
            return View();
        }

        public IActionResult LogInPage()
        {
            return View();
        }

        public IActionResult SignUpPage()
        {
            return View();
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