using System.Security.Claims;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class PedidosController : Controller
    {
        private readonly IPedidoService _service;
        public PedidosController(IPedidoService service) => _service = service;

        public async Task<IActionResult> Index()
        {
            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return View(await _service.ListarAsync(idUsuario));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (exito, mensaje) = await _service.CancelarAsync(id, idUsuario);

            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = exito ? "success" : "warning";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Seguimiento(int id)
        {
            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var pedido = await _service.ObtenerSeguimientoAsync(id, idUsuario);
            return pedido == null ? NotFound() : View(pedido);
        }
    }
}