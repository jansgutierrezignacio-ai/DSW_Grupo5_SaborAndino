using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class DetallePedidoRepository : IDetallePedidoRepository
    {
        private readonly SaborAndinoContext _context;

        public DetallePedidoRepository(SaborAndinoContext context)
        {
            _context = context;
        }

        public async Task<List<DetallePedido>> ListarAsync()
        {
            return await _context.DetallePedidos
                .Include(d => d.IdPedidoNavigation)
                .Include(d => d.IdPlatoNavigation)
                .OrderByDescending(d => d.IdDetalle)
                .ToListAsync();
        }

        public async Task<DetallePedido?> ObtenerPorIdAsync(int id)
        {
            return await _context.DetallePedidos
                .Include(d => d.IdPedidoNavigation)
                .Include(d => d.IdPlatoNavigation)
                .FirstOrDefaultAsync(d => d.IdDetalle == id);
        }

        public async Task<List<Pedido>> ListarPedidosAsync()
        {
            return await _context.Pedidos
                .OrderByDescending(p => p.IdPedido)
                .ToListAsync();
        }

        public async Task<List<Plato>> ListarPlatosAsync()
        {
            return await _context.Platos
                .OrderBy(p => p.NombrePlato)
                .ToListAsync();
        }

        public async Task<Plato?> ObtenerPlatoPorIdAsync(int idPlato)
        {
            return await _context.Platos.FindAsync(idPlato);
        }

        public async Task CrearAsync(DetallePedido detalle)
        {
            _context.DetallePedidos.Add(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(DetallePedido detalle)
        {
            _context.DetallePedidos.Update(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(DetallePedido detalle)
        {
            _context.DetallePedidos.Remove(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task RecalcularTotalPedidoAsync(int idPedido)
        {
            var pedido = await _context.Pedidos.FindAsync(idPedido);
            if (pedido == null) return;

            var total = await _context.DetallePedidos
                .Where(d => d.IdPedido == idPedido)
                .SumAsync(d => (decimal?)d.Subtotal) ?? 0m;

            pedido.Total = total;
            await _context.SaveChangesAsync();
        }
    }
}