using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Session__Cookies___Role_Based_Cookie_Lab_Task.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Username = User.Identity?.Name;
            ViewBag.IsAdmin = User.IsInRole("Admin");
            ViewBag.IsManager = User.IsInRole("Manager");
            ViewBag.IsUser = User.IsInRole("User");
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Management()
        {
            return View();
        }
    }
}