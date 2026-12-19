using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        // GET: /Usuario?buscar=texto&idRol=1
        // Solo personal: Administrador, Restaurante y Repartidor
        public async Task<IActionResult> Index(string? buscar, int? idRol)
        {
            var lista = await _service.FiltrarPersonalAsync(buscar, idRol);

            ViewBag.Buscar = buscar;
            ViewBag.IdRolFiltro = idRol;
            await CargarRolesAsync(idRol);

            return View(lista);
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
            LimpiarNavegaciones();
            ModelState.Remove(nameof(Usuario.FechaRegistro));

            if (!ModelState.IsValid)
            {
                await CargarRolesAsync(usuario.IdRol);
                return View(usuario);
            }

            var resultado = await _service.CrearAsync(usuario);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(resultado.Campo ?? string.Empty, resultado.Error!);
                await CargarRolesAsync(usuario.IdRol);
                return View(usuario);
            }

            TempData["Mensaje"] = "Usuario registrado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Usuario/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _service.ObtenerPorIdAsync(id);
            if (usuario == null)
                return NotFound();

            // Los clientes se gestionan en su propio apartado
            if (usuario.IdRolNavigation?.NombreRol == "Cliente")
                return RedirectToAction("Editar", "Clientes", new { id });

            // No se envía la clave actual a la vista.
            usuario.Clave = string.Empty;

            await CargarRolesAsync(usuario.IdRol);
            return View(usuario);
        }

        // POST: /Usuario/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Usuario usuario)
        {
            if (id != usuario.IdUsuario)
                return BadRequest();

            LimpiarNavegaciones();
            ModelState.Remove(nameof(Usuario.FechaRegistro));
            // La clave es opcional al editar: si se deja vacía se conserva la actual.
            ModelState.Remove(nameof(Usuario.Clave));

            if (!ModelState.IsValid)
                return await VolverAEditarAsync(usuario);

            var resultado = await _service.ActualizarAsync(usuario);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(resultado.Campo ?? string.Empty, resultado.Error!);
                return await VolverAEditarAsync(usuario);
            }

            TempData["Mensaje"] = "Usuario actualizado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Usuario/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (idActual != null && idActual == id.ToString())
            {
                TempData["Mensaje"] = "No puedes eliminar el usuario con el que has iniciado sesión.";
                TempData["TipoMensaje"] = "warning";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _service.EliminarAsync(id);
            TempData["Mensaje"] = resultado.Mensaje;
            TempData["TipoMensaje"] = resultado.Tipo;
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> VolverAEditarAsync(Usuario usuario)
        {
            var existente = await _service.ObtenerPorIdAsync(usuario.IdUsuario);
            if (existente != null)
                usuario.FechaRegistro = existente.FechaRegistro;

            usuario.Clave = string.Empty;
            await CargarRolesAsync(usuario.IdRol);
            return View(usuario);
        }

        private void LimpiarNavegaciones()
        {
            ModelState.Remove(nameof(Usuario.IdRolNavigation));
            ModelState.Remove(nameof(Usuario.Pedidos));
        }

        // El desplegable de roles no incluye "Cliente"
        private async Task CargarRolesAsync(int? idRolSeleccionado = null)
        {
            var roles = await _service.ListarRolesPersonalAsync();
            ViewBag.Roles = new SelectList(roles, nameof(Rol.IdRol), nameof(Rol.NombreRol), idRolSeleccionado);
        }
    }
}