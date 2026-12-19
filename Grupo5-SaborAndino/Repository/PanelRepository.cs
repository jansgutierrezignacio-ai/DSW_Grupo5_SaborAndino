using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class PanelRepository : IPanelRepository
    {
        private readonly SaborAndinoContext _context;
        public PanelRepository(SaborAndinoContext context) => _context = context;

        public Task<int> ContarPedidosDesdeAsync(DateTime desde) =>
            _context.Pedidos.CountAsync(p => p.FechaPedido >= desde && p.EstadoPedido != "Cancelado");

        public async Task<decimal> SumarCobradoDesdeAsync(DateTime desde) =>
            await _context.Pedidos
                .Where(p => p.FechaPedido >= desde && p.EstadoPedido == "Pagado")
                .SumAsync(p => (decimal?)p.Total) ?? 0;

        public Task<Dictionary<string, int>> ContarPedidosPorEstadoAsync() =>
            _context.Pedidos
                .GroupBy(p => p.EstadoPedido)
                .Select(g => new { Estado = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.Estado, x => x.Total);

        public Task<int> ContarClientesAsync() =>
            _context.Usuarios.CountAsync(u => u.IdRolNavigation.NombreRol == "Cliente");

        public Task<List<Pedido>> UltimosPedidosAsync(int cantidad) =>
            _context.Pedidos
                .Include(p => p.IdUsuarioNavigation)
                .OrderByDescending(p => p.FechaPedido)
                .Take(cantidad)
                .ToListAsync();

        public Task<List<PlatoVendido>> PlatosMasVendidosAsync(int cantidad) =>
            _context.DetallePedidos
                .Where(d => d.IdPedidoNavigation.EstadoPedido != "Cancelado")
                .GroupBy(d => d.IdPlatoNavigation.NombrePlato)
                .Select(g => new PlatoVendido { Plato = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                .OrderByDescending(x => x.Cantidad)
                .Take(cantidad)
                .ToListAsync();
    }
}