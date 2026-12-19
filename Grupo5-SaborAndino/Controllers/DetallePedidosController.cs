using System.Security.Claims;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador,Restaurante,Repartidor")]
    public class DetallePedidosController : Controller
    {
        private readonly IPedidoService _service;
        public DetallePedidosController(IPedidoService service) => _service = service;

        public async Task<IActionResult> Index(string? estado, string? buscar)
        {
            var (pedidos, conteo) = await _service.BuscarAsync(estado, buscar);
            ViewBag.Estado = estado;
            ViewBag.Buscar = buscar;
            ViewBag.Conteo = conteo;
            return View(pedidos);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var pedido = await _service.ObtenerCompletoAsync(id);
            return pedido == null ? NotFound() : View(pedido);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Avanzar(int id)
        {
            var rol = User.FindFirstValue(ClaimTypes.Role)!;
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario);
            var (exito, mensaje) = await _service.AvanzarEstadoAsync(id, rol, idUsuario);
            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = exito ? "success" : "warning";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [Authorize(Roles = "Administrador,Restaurante")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var rol = User.FindFirstValue(ClaimTypes.Role);
            var (exito, mensaje) = await _service.CancelarAdminAsync(id, rol);
            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = exito ? "success" : "warning";
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}