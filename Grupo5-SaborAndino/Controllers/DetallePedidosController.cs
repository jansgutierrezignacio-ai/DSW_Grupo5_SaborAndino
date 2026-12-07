using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Grupo5_SaborAndino.Controllers
{
    public class DetallePedidosController : Controller
    {
        private readonly IDetallePedidoService _service;

        public DetallePedidosController(IDetallePedidoService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _service.ListarAsync();
            return View(lista);
        }

        public async Task<IActionResult> Crear()
        {
            await CargarListasAsync();
            return View(new DetallePedido { Cantidad = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(DetallePedido detalle)
        {
            ModelState.Remove("IdPedidoNavigation");
            ModelState.Remove("IdPlatoNavigation");

            if (!ModelState.IsValid)
            {
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            var resultado = await _service.CrearAsync(detalle);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(resultado.Campo ?? string.Empty, resultado.Error!);
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            TempData["Mensaje"] = "Detalle de pedido registrado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var detalle = await _service.ObtenerPorIdAsync(id);
            if (detalle == null)
                return NotFound();

            await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, DetallePedido detalle)
        {
            if (id != detalle.IdDetalle)
                return BadRequest();

            ModelState.Remove("IdPedidoNavigation");
            ModelState.Remove("IdPlatoNavigation");

            if (!ModelState.IsValid)
            {
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            var resultado = await _service.ActualizarAsync(detalle);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(resultado.Campo ?? string.Empty, resultado.Error!);
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            TempData["Mensaje"] = "Detalle de pedido actualizado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _service.EliminarAsync(id);
            TempData["Mensaje"] = resultado.Mensaje;
            TempData["TipoMensaje"] = resultado.Tipo;
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListasAsync(int? idPedido = null, int? idPlato = null)
        {
            var pedidos = await _service.ListarPedidosAsync();
            var platos = await _service.ListarPlatosAsync();

            ViewBag.IdPedido = new SelectList(pedidos, "IdPedido", "IdPedido", idPedido);
            ViewBag.IdPlato = new SelectList(platos, "IdPlato", "NombrePlato", idPlato);
            ViewBag.Pedidos = ViewBag.IdPedido;
            ViewBag.Platos = ViewBag.IdPlato;
            ViewBag.PreciosPlatos = platos.ToDictionary(p => p.IdPlato, p => p.Precio);
        }
    }
}