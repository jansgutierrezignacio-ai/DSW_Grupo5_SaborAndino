using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Controllers
{
    public class DetallePedidosController : Controller
    {
        private readonly SaborAndinoContext _context;

        public DetallePedidosController(SaborAndinoContext context)
        {
            _context = context;
        }

        // GET: DetallePedidos
        public async Task<IActionResult> Index()
        {
            var lista = await _context.DetallePedidos
                .Include(d => d.IdPedidoNavigation)
                    .ThenInclude(p => p.IdMesaNavigation)
                .Include(d => d.IdPlatoNavigation)
                .OrderByDescending(d => d.IdPedido)
                .ThenBy(d => d.IdDetalle)
                .ToListAsync();

            return View(lista);
        }

        // GET: DetallePedidos/Crear
        public async Task<IActionResult> Crear()
        {
            await CargarListasAsync();
            return View(new DetallePedido { Cantidad = 1 });
        }

        // POST: DetallePedidos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(DetallePedido detalle)
        {
            ModelState.Remove("IdPedidoNavigation");
            ModelState.Remove("IdPlatoNavigation");

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");
            }

            if (detalle.PrecioUnitario <= 0)
            {
                ModelState.AddModelError("PrecioUnitario", "El precio unitario debe ser mayor a 0.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            // No asignamos Subtotal porque SQL Server lo calcula automáticamente
            detalle.Subtotal = null;

            _context.DetallePedidos.Add(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalPedidoAsync(detalle.IdPedido);

            TempData["Mensaje"] = "Detalle de pedido registrado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // GET: DetallePedidos/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var detalle = await _context.DetallePedidos.FindAsync(id);
            if (detalle == null)
            {
                return NotFound();
            }

            await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
            return View(detalle);
        }

        // POST: DetallePedidos/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, DetallePedido detalle)
        {
            if (id != detalle.IdDetalle)
            {
                return BadRequest();
            }

            ModelState.Remove("IdPedidoNavigation");
            ModelState.Remove("IdPlatoNavigation");

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");
            }

            if (detalle.PrecioUnitario <= 0)
            {
                ModelState.AddModelError("PrecioUnitario", "El precio unitario debe ser mayor a 0.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListasAsync(detalle.IdPedido, detalle.IdPlato);
                return View(detalle);
            }

            var detalleDb = await _context.DetallePedidos.FindAsync(id);
            if (detalleDb == null)
            {
                return NotFound();
            }

            int pedidoAnteriorId = detalleDb.IdPedido;

            detalleDb.IdPedido = detalle.IdPedido;
            detalleDb.IdPlato = detalle.IdPlato;
            detalleDb.Cantidad = detalle.Cantidad;
            detalleDb.PrecioUnitario = detalle.PrecioUnitario;

            await _context.SaveChangesAsync();

            await ActualizarTotalPedidoAsync(detalleDb.IdPedido);
            if (pedidoAnteriorId != detalleDb.IdPedido)
            {
                await ActualizarTotalPedidoAsync(pedidoAnteriorId);
            }

            TempData["Mensaje"] = "Detalle de pedido actualizado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // POST: DetallePedidos/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var detalle = await _context.DetallePedidos.FindAsync(id);
            if (detalle == null)
            {
                return NotFound();
            }

            int idPedido = detalle.IdPedido;

            _context.DetallePedidos.Remove(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalPedidoAsync(idPedido);

            TempData["Mensaje"] = "Detalle eliminado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListasAsync(int? pedidoSeleccionado = null, int? platoSeleccionado = null)
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.IdMesaNavigation)
                .OrderByDescending(p => p.IdPedido)
                .Select(p => new
                {
                    p.IdPedido,
                    Texto = $"Pedido #{p.IdPedido} - Mesa {p.IdMesaNavigation.NumeroMesa} ({p.EstadoPedido})"
                })
                .ToListAsync();

            var platos = await _context.Platos
                .Where(p => p.Estado)
                .OrderBy(p => p.NombrePlato)
                .ToListAsync();

            ViewBag.Pedidos = new SelectList(pedidos, "IdPedido", "Texto", pedidoSeleccionado);
            ViewBag.Platos = new SelectList(platos, "IdPlato", "NombrePlato", platoSeleccionado);
            ViewBag.PreciosPlatos = platos.ToDictionary(p => p.IdPlato, p => p.Precio);
        }

        private async Task ActualizarTotalPedidoAsync(int idPedido)
        {
            var pedido = await _context.Pedidos.FindAsync(idPedido);
            if (pedido != null)
            {
                var nuevoTotal = await _context.DetallePedidos
                    .Where(d => d.IdPedido == idPedido)
                    .SumAsync(d => (decimal?)(d.Cantidad * d.PrecioUnitario)) ?? 0m;

                pedido.Total = nuevoTotal;
                await _context.SaveChangesAsync();
            }
        }
    }
}