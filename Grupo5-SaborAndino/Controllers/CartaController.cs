using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Grupo5_SaborAndino.Controllers
{
    public class CartaController : Controller
    {
        private readonly IPlatoService _service;
        public CartaController(IPlatoService service) => _service = service;

        public async Task<IActionResult> Index(string? buscar, int? idCategoria)
        {
            // Solo platos activos y con stock
            var platos = (await _service.ListarAsync())
                .Where(p => p.Estado && p.Stock > 0);

            if (!string.IsNullOrWhiteSpace(buscar))
                platos = platos.Where(p => p.NombrePlato.Contains(buscar.Trim(), StringComparison.OrdinalIgnoreCase));

            if (idCategoria.HasValue)
                platos = platos.Where(p => p.IdCategoria == idCategoria.Value);

            ViewBag.Buscar = buscar;
            ViewBag.Categorias = new SelectList(await _service.ListarCategoriasAsync(),
                "IdCategoria", "NombreCategoria", idCategoria);

            return View(platos.ToList());
        }
    }
}