using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly SaborAndinoContext _context;
        public PedidoRepository(SaborAndinoContext context) => _context = context;

        public Task<List<Pedido>> ListarAsync(int? idUsuario)
        {
            var consulta = _context.Pedidos
                .Include(p => p.IdUsuarioNavigation)
                .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
                .AsQueryable();

            if (idUsuario.HasValue)
                consulta = consulta.Where(p => p.IdUsuario == idUsuario.Value);

            return consulta.OrderByDescending(p => p.FechaPedido).ToListAsync();
        }

        public Task<Pedido?> ObtenerDeUsuarioAsync(int idPedido, int idUsuario) =>
            _context.Pedidos.FirstOrDefaultAsync(p => p.IdPedido == idPedido && p.IdUsuario == idUsuario);

        public async Task GuardarConStockAsync(Pedido pedido)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var d in pedido.DetallePedidos)
                {
                    var plato = await _context.Platos.FindAsync(d.IdPlato);
                    if (plato == null || !plato.Estado || plato.Stock < d.Cantidad)
                        throw new InvalidOperationException(
                            $"Ya no hay suficiente stock de {plato?.NombrePlato ?? "un plato"}.");
                    plato.Stock -= d.Cantidad;
                }

                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                _context.ChangeTracker.Clear();   
                throw;
            }
        }
        
        public Task<Pedido?> ObtenerConDetalleAsync(int idPedido, int? idUsuario)
        {
            var consulta = _context.Pedidos
                .Include(p => p.DetallePedidos)
                .Where(p => p.IdPedido == idPedido);

            if (idUsuario.HasValue)
                consulta = consulta.Where(p => p.IdUsuario == idUsuario.Value);

            return consulta.FirstOrDefaultAsync();
        }
  

        public async Task CancelarConStockAsync(Pedido pedido)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var d in pedido.DetallePedidos)
                {
                    var plato = await _context.Platos.FindAsync(d.IdPlato);
                    if (plato != null) plato.Stock += d.Cantidad;
                }

                pedido.EstadoPedido = "Cancelado";
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }
        public Task<List<Pedido>> ListarTodosAsync(string? estado)
        {
            var consulta = _context.Pedidos
                .Include(p => p.IdUsuarioNavigation)
                .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(estado))
                consulta = consulta.Where(p => p.EstadoPedido == estado);

            return consulta.OrderByDescending(p => p.FechaPedido).ToListAsync();
        }
        public Task<List<Pedido>> ListarParaCocinaAsync() =>
    _context.Pedidos
        .Include(p => p.IdUsuarioNavigation)
        .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
        .Where(p => p.EstadoPedido == "Pendiente" || p.EstadoPedido == "En Preparación")
        .OrderBy(p => p.FechaPedido)
        .ToListAsync();

        public Task<List<Pedido>> ListarParaRepartidorAsync(int idRepartidor) =>
    _context.Pedidos
        .Include(p => p.IdUsuarioNavigation)
        .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
        .Where(p => p.EstadoPedido == "Listo"
                 || (p.IdRepartidor == idRepartidor
                     && (p.EstadoPedido == "En camino" || p.EstadoPedido == "Entregado")))
        .OrderBy(p => p.FechaPedido)
        .ToListAsync();


        public Task<Pedido?> ObtenerCompletoAsync(int idPedido) =>
            _context.Pedidos
                .Include(p => p.IdRepartidorNavigation)

                .Include(p => p.IdUsuarioNavigation)
                .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
                .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        public async Task CambiarEstadoAsync(Pedido pedido, string nuevoEstado)
        {
            pedido.EstadoPedido = nuevoEstado;
            await _context.SaveChangesAsync();
        }

        public Task GuardarCambiosAsync() => _context.SaveChangesAsync();
        public Task<Pedido?> ObtenerSeguimientoAsync(int idPedido, int idUsuario) =>
    _context.Pedidos
        .Include(p => p.IdRepartidorNavigation)
        .Include(p => p.DetallePedidos).ThenInclude(d => d.IdPlatoNavigation)
        .FirstOrDefaultAsync(p => p.IdPedido == idPedido && p.IdUsuario == idUsuario);

        public Task<List<Pedido>> ListarHistorialRepartidorAsync(int idRepartidor) =>
            _context.Pedidos
                .Include(p => p.IdUsuarioNavigation)
                .Where(p => p.IdRepartidor == idRepartidor && p.EstadoPedido == "Pagado")
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();
        public async Task EliminarAsync(Pedido pedido, bool restaurarStock)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                if (restaurarStock)
                {
                    foreach (var d in pedido.DetallePedidos)
                    {
                        var plato = await _context.Platos.FindAsync(d.IdPlato);
                        if (plato != null) plato.Stock += d.Cantidad;
                    }
                }

                _context.DetallePedidos.RemoveRange(pedido.DetallePedidos);
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }

    }
}