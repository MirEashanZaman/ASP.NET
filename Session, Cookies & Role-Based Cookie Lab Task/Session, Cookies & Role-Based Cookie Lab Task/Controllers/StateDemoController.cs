using Microsoft.AspNetCore.Mvc;

namespace Session__Cookies___Role_Based_Cookie_Lab_Task.Controllers
{
    public class StateDemoController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.SessionUser = HttpContext.Session.GetString("DemoUser") ?? "Not Set";
            ViewBag.SessionCounter = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            ViewBag.ThemeCookie = Request.Cookies["UserTheme"] ?? "Default (Light)";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetSessionData(string username)
        {
            HttpContext.Session.SetString("DemoUser", string.IsNullOrWhiteSpace(username) ? "Guest" : username);
            int count = (HttpContext.Session.GetInt32("VisitCount") ?? 0) + 1;
            HttpContext.Session.SetInt32("VisitCount", count);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetThemeCookie(string theme)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                IsEssential = true
            };
            Response.Cookies.Append("UserTheme", theme ?? "Light Mode", cookieOptions);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearState()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserTheme");
            return RedirectToAction(nameof(Index));
        }
    }
}