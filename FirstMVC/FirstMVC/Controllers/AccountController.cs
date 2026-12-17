using FirstMVC.Data;
using FirstMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVC.Controllers
{
    public class AccountController(FirstMvcContext _context) : Controller
    {
        public IActionResult Index()
        {
            var name = Request.Cookies["Name"] ?? "Not Found";

            if (name != "Not Found")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginModel model)
        {
            if (ModelState.IsValid == false)
                return View(model);

            var ui = _context.UserInfos.FirstOrDefault(e =>
                e.Email == model.Email &&
                e.Password == model.Password);

            if (ui == null)
            {
                ModelState.AddModelError("Email", "Invalid Email or Password.");
                return View(model);
            }

            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7)
            };

            Response.Cookies.Append("Name", ui.Name, options);
            Response.Cookies.Append("Role", ui.Role, options);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Account");
        }
    }
}
