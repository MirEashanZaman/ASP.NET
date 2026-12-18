
using FirstMVC.Data;
using FirstMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace FirstMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly FirstMvcContext _context;

        public AccountController(FirstMvcContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ui = _context.UserInfos.FirstOrDefault(e =>
                e.Email == model.Email &&
                e.Password == model.Password);

            if (ui == null)
            {
                ModelState.AddModelError("Email", "Invalid Email or Password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, ui.Name),
                new Claim(ClaimTypes.Email, ui.Email),
                new Claim(ClaimTypes.Role, ui.Role)
            };

            var identity = new ClaimsIdentity(claims, "MyApp");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyApp", principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyApp");

            return RedirectToAction("Index", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
