using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Grupo5_SaborAndino.Controllers
{
    public class PlatosController : Controller
    {
        private readonly IPlatoService _service;
        public PlatosController(IPlatoService service) => _service = service;

        public async Task<IActionResult> Index() => View(await _service.ListarAsync());

        public Task<IActionResult> Crear() => Formulario("Crear", new Plato { Estado = true });

        public async Task<IActionResult> Editar(int id)
        {
            var plato = await _service.ObtenerPorIdAsync(id);
            return plato == null ? NotFound() : await Formulario("Editar", plato);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Crear(Plato plato)
        {
            plato.IdPlato = 0;
            return Guardar("Crear", plato);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Plato plato) =>
            id != plato.IdPlato ? BadRequest() : await Guardar("Editar", plato);

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            TempData["Mensaje"] = await _service.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> Guardar(string vista, Plato plato)
        {
            ModelState.Remove(nameof(Plato.IdCategoriaNavigation));
            if (ModelState.IsValid)
            {
                var error = await _service.GuardarAsync(plato);
                if (error == null)
                {
                    TempData["Mensaje"] = "Plato guardado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }
            return await Formulario(vista, plato);
        }

        private async Task<IActionResult> Formulario(string vista, Plato plato)
        {
            ViewBag.Categorias = new SelectList(await _service.ListarCategoriasAsync(),
                "IdCategoria", "NombreCategoria", plato.IdCategoria);
            return View(vista, plato);
        }
    }
}

