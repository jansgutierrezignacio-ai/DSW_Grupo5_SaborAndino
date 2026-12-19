using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Repartidor")]
    public class EntregasController : Controller
    {
        private readonly IPedidoService _service;
        public EntregasController(IPedidoService service) => _service = service;

        private int IdUsuarioActual() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index() =>
            View(await _service.ListarParaRepartidorAsync(IdUsuarioActual()));

        // Recoger (Listo → En camino), Entregar (En camino → Entregado), Cobrar (Entregado → Pagado)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Avanzar(int id)
        {
            var rol = User.FindFirstValue(ClaimTypes.Role)!;
            var (exito, mensaje) = await _service.AvanzarEstadoAsync(id, rol, IdUsuarioActual());
            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = exito ? "success" : "warning";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Historial()
        {
            var (pedidos, entregasHoy, cobradoHoy) =
                await _service.HistorialRepartidorAsync(IdUsuarioActual());
            ViewBag.EntregasHoy = entregasHoy;
            ViewBag.CobradoHoy = cobradoHoy;
            return View(pedidos);
        }

    }
}