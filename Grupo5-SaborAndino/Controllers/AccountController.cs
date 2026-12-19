using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Grupo5_SaborAndino.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult AccessDenied() => View();
        private readonly SaborAndinoContext _context;
        public AccountController(SaborAndinoContext context) => _context = context;

        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string? correo, string? clave, string? returnUrl = null)
        {
            var usuario = await _context.Usuarios.Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(u => u.Correo == (correo ?? "").Trim() && u.Estado);

            if (usuario == null || usuario.Clave != clave)
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
                return View();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new(ClaimTypes.Name, $"{usuario.Nombres} {usuario.Apellidos}"),
                new(ClaimTypes.Role, usuario.IdRolNavigation.NombreRol)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);

            return usuario.IdRolNavigation.NombreRol switch
            {
                "Restaurante" => RedirectToAction("Index", "Cocina"),
                "Administrador" => RedirectToAction("Index", "Panel"),
                "Repartidor" => RedirectToAction("Index", "Entregas"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Registro() => View(new RegistroViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel datos)
        {
            if (!ModelState.IsValid) return View(datos);

            var correo = datos.Correo.Trim();
            if (await _context.Usuarios.AnyAsync(u => u.Correo == correo))
            {
                ModelState.AddModelError("Correo", "Ese correo ya está registrado.");
                return View(datos);
            }
            var rol = await _context.Rols.FirstOrDefaultAsync(r => r.NombreRol == "Cliente");
            if (rol == null)
            {
                ModelState.AddModelError(string.Empty, "No existe el rol Cliente.");
                return View(datos);
            }

            _context.Usuarios.Add(new Usuario
            {
                Nombres = datos.Nombres.Trim(),
                Apellidos = datos.Apellidos.Trim(),
                Correo = correo,
                Telefono = datos.Telefono?.Trim(),
                Clave = datos.Clave,
                IdRol = rol.IdRol,
                Estado = true,
                FechaRegistro = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cuenta creada. Ahora inicia sesión.";
            return RedirectToAction(nameof(Login));
        }
    }
}