using FirstMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FirstMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var name = HttpContext.Session.GetString("Name") ?? "Not Found";
            if (name != "Not Found")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        public IActionResult Privacy()
        {
            var name = HttpContext.Session.GetString("Name") ?? "Not Found";
            if (name != "Not Found")
            {
                return RedirectToAction("Index", "Account");
            }

            var role = HttpContext.Session.GetString("Role") ?? "Not Found";
            if (role != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
