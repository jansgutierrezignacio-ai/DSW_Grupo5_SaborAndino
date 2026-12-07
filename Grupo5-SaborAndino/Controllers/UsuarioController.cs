using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Rendering;

public class UsuarioController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    // GET: /Usuario
    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarioRepository.ListarAsync();
        return View(usuarios);
    }

    // GET: /Usuario/Crear
    public async Task<IActionResult> Crear()
    {
        await CargarRolesAsync();
        return View(new Usuario { Estado = true, FechaRegistro = DateTime.Now });
    }

    // POST: /Usuario/Crear
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Usuario usuario)
    {
        ModelState.Remove(nameof(Usuario.IdRolNavigation));
        ModelState.Remove(nameof(Usuario.Pedidos));

        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            return View(usuario);
        }

        var creado = await _usuarioRepository.RegistrarAsync(usuario);
        if (!creado)
        {
            ModelState.AddModelError(string.Empty, "No se pudo registrar el usuario.");
            await CargarRolesAsync();
            return View(usuario);
        }

        TempData["Mensaje"] = "Usuario registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Usuario/Editar/5
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _usuarioRepository.BuscarPorIdAsync(id);
        if (usuario == null) return NotFound();

        await CargarRolesAsync();
        return View(usuario);
    }

    // POST: /Usuario/Editar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Usuario usuario)
    {
        ModelState.Remove(nameof(Usuario.IdRolNavigation));
        ModelState.Remove(nameof(Usuario.Pedidos));

        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            return View(usuario);
        }

        var actualizado = await _usuarioRepository.EditarAsync(id, usuario);
        if (!actualizado)
        {
            ModelState.AddModelError(string.Empty, "No se pudo actualizar el usuario.");
            await CargarRolesAsync();
            return View(usuario);
        }

        TempData["Mensaje"] = "Usuario actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Usuario/Eliminar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _usuarioRepository.BorrarAsync(id);
        TempData["Mensaje"] = eliminado
            ? "Usuario eliminado correctamente."
            : "No se pudo eliminar el usuario.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Usuario/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new Usuario());
    }

    // POST: /Usuario/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string correo, string clave, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        var usuario = await _usuarioRepository.ValidarLoginAsync(correo, clave);
        if (usuario == null)
        {
            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos, o usuario inactivo.");
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, $"{usuario.Nombres} {usuario.Apellidos}".Trim()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.IdRolNavigation?.NombreRol ?? usuario.IdRol.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // POST: /Usuario/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task CargarRolesAsync()
    {
        var roles = await _usuarioRepository.ListarRolesAsync();
        ViewBag.Roles = new SelectList(roles, nameof(Rol.IdRol), nameof(Rol.NombreRol));
    }
}
