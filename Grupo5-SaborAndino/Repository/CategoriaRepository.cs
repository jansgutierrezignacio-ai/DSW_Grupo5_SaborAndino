using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly SaborAndinoContext _context;

        public CategoriaRepository(SaborAndinoContext context)
        {
            _context = context;
        }

        public async Task<List<Categorium>> ListarAsync()
        {
            return await _context.Categoria
                .OrderBy(c => c.IdCategoria)
                .ToListAsync();
        }

        public async Task<Categorium?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categoria.FindAsync(id);
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
        {
            return await _context.Categoria.AnyAsync(c =>
                c.NombreCategoria == nombre &&
                (!excluirId.HasValue || c.IdCategoria != excluirId.Value));
        }

        public async Task<bool> TienePlatosAsync(int idCategoria)
        {
            return await _context.Platos.AnyAsync(p => p.IdCategoria == idCategoria);
        }

        public async Task CrearAsync(Categorium categoria)
        {
            _context.Categoria.Add(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Categorium categoria)
        {
            _context.Categoria.Update(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Categorium categoria)
        {
            _context.Categoria.Remove(categoria);
            await _context.SaveChangesAsync();
        }
    }
}