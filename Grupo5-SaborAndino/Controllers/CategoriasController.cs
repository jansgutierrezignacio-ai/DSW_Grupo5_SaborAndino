using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador,Restaurante")]
    public class CategoriasController : Controller
    {
        private readonly SaborAndinoContext _context;

        public CategoriasController(SaborAndinoContext context)
        {
            _context = context;
        }

        // GET: Categorias
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Categoria
                .OrderBy(c => c.IdCategoria)
                .ToListAsync();
            return View(lista);
        }

        // GET: Categorias/Crear
        public IActionResult Crear()
        {
            return View(new Categorium { Estado = true });
        }

        // POST: Categorias/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Categorium categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
            {
                ModelState.AddModelError("NombreCategoria", "El nombre de la categoría es obligatorio.");
            }
            else if (await _context.Categoria.AnyAsync(c => c.NombreCategoria == categoria.NombreCategoria.Trim()))
            {
                ModelState.AddModelError("NombreCategoria", "Ya existe una categoría con ese nombre.");
            }

            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            categoria.NombreCategoria = categoria.NombreCategoria.Trim();
            categoria.Descripcion = categoria.Descripcion?.Trim();

            _context.Categoria.Add(categoria);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Categoría registrada correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // GET: Categorias/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: Categorias/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Categorium categoria)
        {
            if (id != categoria.IdCategoria)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
            {
                ModelState.AddModelError("NombreCategoria", "El nombre de la categoría es obligatorio.");
            }
            else if (await _context.Categoria.AnyAsync(c => c.NombreCategoria == categoria.NombreCategoria.Trim() && c.IdCategoria != id))
            {
                ModelState.AddModelError("NombreCategoria", "Ya existe otra categoría con ese nombre.");
            }

            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            categoria.NombreCategoria = categoria.NombreCategoria.Trim();
            categoria.Descripcion = categoria.Descripcion?.Trim();

            _context.Update(categoria);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Categoría actualizada correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // POST: Categorias/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }

            bool tienePlatos = await _context.Platos.AnyAsync(p => p.IdCategoria == id);
            if (tienePlatos)
            {
                TempData["Mensaje"] = "No se puede eliminar la categoría porque tiene platos asociados. Puedes desactivarla desde Editar.";
                TempData["TipoMensaje"] = "warning";
                return RedirectToAction(nameof(Index));
            }

            _context.Categoria.Remove(categoria);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Categoría eliminada correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }
    }
}