using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class PlatoRepository : IPlatoRepository
    {
        private readonly SaborAndinoContext _context;
        public PlatoRepository(SaborAndinoContext context) => _context = context;

        public Task<List<Plato>> ListarAsync() =>
           _context.Platos.Include(p => p.IdCategoriaNavigation)
    .OrderBy(p => p.IdCategoriaNavigation.NombreCategoria)
    .ThenBy(p => p.NombrePlato).ToListAsync();

        public async Task<Plato?> ObtenerPorIdAsync(int id) => await _context.Platos.FindAsync(id);

        public Task<List<Categorium>> ListarCategoriasAsync() =>
            _context.Categoria.Where(c => c.Estado).OrderBy(c => c.NombreCategoria).ToListAsync();

        public Task<bool> TienePedidosAsync(int id) => _context.DetallePedidos.AnyAsync(d => d.IdPlato == id);

        public async Task CrearAsync(Plato plato) { _context.Platos.Add(plato); await _context.SaveChangesAsync(); }
        public async Task ActualizarAsync(Plato plato) { _context.Platos.Update(plato); await _context.SaveChangesAsync(); }
        public async Task EliminarAsync(Plato plato) { _context.Platos.Remove(plato); await _context.SaveChangesAsync(); }
    }
}
