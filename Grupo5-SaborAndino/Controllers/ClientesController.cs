using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers
{
    // Gestión de clientes: son las cuentas con rol "Cliente" que se crean desde "Registrarse"
    [Authorize(Roles = "Administrador")]
    public class ClientesController : Controller
    {
        private const string RolCliente = "Cliente";
        private readonly IUsuarioService _service;

        public ClientesController(IUsuarioService service)
        {
            _service = service;
        }

        // GET: /Clientes?buscar=texto&estado=activo
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            return View(await _service.FiltrarClientesAsync(buscar, estado));
        }

        // GET: /Clientes/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente == null || cliente.IdRolNavigation?.NombreRol != RolCliente)
                return NotFound();

            cliente.Clave = string.Empty;   // la clave actual no se envía a la vista
            return View(cliente);
        }

        // POST: /Clientes/Editar/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Usuario cliente)
        {
            if (id != cliente.IdUsuario)
                return BadRequest();

            var existente = await _service.ObtenerPorIdAsync(id);
            if (existente == null || existente.IdRolNavigation?.NombreRol != RolCliente)
                return NotFound();

            ModelState.Remove(nameof(Usuario.IdRolNavigation));
            ModelState.Remove(nameof(Usuario.Pedidos));
            ModelState.Remove(nameof(Usuario.FechaRegistro));
            ModelState.Remove(nameof(Usuario.Clave));   // opcional: vacía = conserva la actual

            cliente.IdRol = existente.IdRol;            // un cliente siempre sigue siendo cliente
            cliente.FechaRegistro = existente.FechaRegistro;

            if (ModelState.IsValid)
            {
                var resultado = await _service.ActualizarAsync(cliente);
                if (resultado.Exito)
                {
                    TempData["Mensaje"] = "Cliente actualizado correctamente.";
                    TempData["TipoMensaje"] = "success";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(resultado.Campo ?? string.Empty, resultado.Error!);
            }

            cliente.Clave = string.Empty;
            return View(cliente);
        }

        // POST: /Clientes/Eliminar/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente == null || cliente.IdRolNavigation?.NombreRol != RolCliente)
                return NotFound();

            var resultado = await _service.EliminarAsync(id);
            TempData["Mensaje"] = resultado.Mensaje.Replace("usuario", "cliente");
            TempData["TipoMensaje"] = resultado.Tipo;
            return RedirectToAction(nameof(Index));
        }
    }
}