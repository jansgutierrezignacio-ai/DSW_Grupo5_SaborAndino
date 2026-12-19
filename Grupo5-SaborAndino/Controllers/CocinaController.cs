using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador,Restaurante")]
    public class CocinaController : Controller
    {
        private readonly IPedidoService _service;
        public CocinaController(IPedidoService service) => _service = service;

        public async Task<IActionResult> Index() =>
            View(await _service.ListarParaCocinaAsync());

        // Pendiente -> En Preparación
        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Preparar(int id) => AvanzarAsync(id);

        // En Preparación -> Listo
        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> MarcarListo(int id) => AvanzarAsync(id);

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Rechazar(int id)
        {
            var rol = User.FindFirstValue(ClaimTypes.Role);
            var (exito, mensaje) = await _service.CancelarAdminAsync(id, rol);
            return Resultado(exito, mensaje);
        }

        private async Task<IActionResult> AvanzarAsync(int id)
        {
            var rol = User.FindFirstValue(ClaimTypes.Role) ?? "";
            var (exito, mensaje) = await _service.AvanzarEstadoAsync(id, rol);
            return Resultado(exito, mensaje);
        }

        private IActionResult Resultado(bool exito, string mensaje)
        {
            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = exito ? "success" : "warning";
            return RedirectToAction(nameof(Index));
        }
    }
}