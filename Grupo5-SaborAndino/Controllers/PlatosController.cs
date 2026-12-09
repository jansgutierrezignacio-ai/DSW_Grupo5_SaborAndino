using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Grupo5_SaborAndino.Controllers
{
    //[Authorize(Roles = "Administrador")] por el momento no se requiere autorización para acceder a los platos
    public class PlatosController : Controller
    {
        private readonly IPlatoService _service;
        public PlatosController(IPlatoService service) => _service = service;

        public async Task<IActionResult> Index(string? buscar)
        {
            var platos = await _service.ListarAsync();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                platos = platos
                    .Where(p => p.NombrePlato.Contains(buscar.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Buscar = buscar;
            return View(platos);
        }

        // GET: abren el formulario
        public Task<IActionResult> Crear() => Formulario("Crear", new Plato { Estado = true });

        public async Task<IActionResult> Editar(int id)
        {
            var plato = await _service.ObtenerPorIdAsync(id);
            return plato == null ? NotFound() : await Formulario("Editar", plato);
        }

        // POST: reciben los datos
        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Crear(Plato plato, IFormFile? imagen)
        {
            plato.IdPlato = 0;
            return Guardar("Crear", plato, imagen);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Plato plato, IFormFile? imagen) =>
            id != plato.IdPlato ? BadRequest() : await Guardar("Editar", plato, imagen);

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            TempData["Mensaje"] = await _service.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> Guardar(string vista, Plato plato, IFormFile? imagen)
        {
            ModelState.Remove(nameof(Plato.IdCategoriaNavigation));

            var extension = Path.GetExtension(imagen?.FileName ?? "").ToLower();
            if (imagen != null && (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(extension)
                                   || imagen.Length > 2 * 1024 * 1024))
                ModelState.AddModelError("", "Use una imagen JPG, PNG o WEBP de hasta 2 MB.");

            if (ModelState.IsValid)
            {
                if (imagen != null)
                {
                    var carpeta = Path.Combine("wwwroot", "img", "platos");
                    Directory.CreateDirectory(carpeta);
                    var nombre = Guid.NewGuid() + extension;
                    using var archivo = System.IO.File.Create(Path.Combine(carpeta, nombre));
                    await imagen.CopyToAsync(archivo);
                    plato.ImagenUrl = "/img/platos/" + nombre;
                }

                var error = await _service.GuardarAsync(plato);
                if (error == null)
                {
                    TempData["Mensaje"] = "Plato guardado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", error);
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