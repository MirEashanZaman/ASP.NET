using Microsoft.AspNetCore.Mvc;
using FirstMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace FirstMVC.Controllers
{
    public class SCController : Controller
    {
        public IActionResult SetData()
        {
            var options = new CookieOptions()
            {
                Expires = DateTime.Now.AddDays(1),
                HttpOnly = true,
                IsEssential = true
            };
            HttpContext.Response.Cookies.Append("Email", "eshan.zaman570@gmail.com", options);
            HttpContext.Session.SetString("Username", "eshan.zaman570");
            return Content("Data set successfully");
        }

        public IActionResult GetData()
        {
            var email = HttpContext.Request.Cookies["Email"] ?? "Not Found";
            var username = HttpContext.Session.GetString("Username") ?? "Not Found";
            return Content("Cookies: " + email + ", Session: " + username);
        }
    }
}
