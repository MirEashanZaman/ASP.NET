using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Session__Cookies___Role_Based_Cookie_Lab_Task.Models;
using System.Security.Claims;

namespace Session__Cookies___Role_Based_Cookie_Lab_Task.Controllers
{
    public class AccountController : Controller
    {
        private record DummyUser(string Email, string Password, string Name, string Role);

        private static readonly List<DummyUser> DummyUsers =
        [
            new("admin@gmail.com", "12345678", "Admin User", "Admin"),
            new("manager@gmail.com", "12345678", "Manager User", "Manager"),
            new("student@gmail.com", "12345678", "Student User", "User")
        ];

        [HttpGet]
        public IActionResult Index(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            var ui = DummyUsers.FirstOrDefault(e =>
                e.Email == model.Email &&
                e.Password == model.Password);

            if (ui == null)
            {
                ModelState.AddModelError("Email", "Invalid Email or Password.");
                ViewData["ReturnUrl"] = returnUrl;
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, ui.Name),
                new(ClaimTypes.Email, ui.Email),
                new(ClaimTypes.Role, ui.Role)
            };

            var identity = new ClaimsIdentity(claims, "MyApp");
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
            };

            await HttpContext.SignInAsync("MyApp", principal, authProperties);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyApp");
            return RedirectToAction(nameof(Index), "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}