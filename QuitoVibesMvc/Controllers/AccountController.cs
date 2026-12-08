using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services;

namespace QuitoVibesMvc.Controllers
{
    public class AccountController : Controller
    {
        private static readonly string[] RolesAdministrativos = { "Admin", "GestorCultural" };

        private readonly IUnitOfWork _uow;
        private readonly ISecurityService _security;
        private readonly IConfiguration _config;

        public AccountController(IUnitOfWork uow, ISecurityService security, IConfiguration config)
        {
            _uow = uow;
            _security = security;
            _config = config;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Eventos");

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            ViewData["ReturnUrl"] = model.ReturnUrl;
            if (!ModelState.IsValid) return View(model);

            var user = await _uow.Users.ObtenerPorLoginAsync(model.Username);
            if (user == null || !_security.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                return View(model);
            }

            // El panel administrativo es solo para personal; los ciudadanos usan el portal web.
            if (!RolesAdministrativos.Contains(user.Rol))
            {
                var portal = _config["PortalCiudadano:Url"] ?? "el Portal Quito Vibes";
                ModelState.AddModelError(string.Empty,
                    $"Las cuentas de ciudadano no tienen acceso al panel administrativo. Ingresa a {portal}.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.GivenName, user.NombreCompleto),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Rol)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4)
                });

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Eventos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "Has cerrado sesión correctamente.";
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
