using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SaborAndinoContext _context;

        public UsuarioRepository(SaborAndinoContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> ListarAsync()
        {
            return await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .OrderBy(u => u.IdUsuario)
                .ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null)
        {
            return await _context.Usuarios.AnyAsync(u =>
                u.Correo == correo &&
                (!excluirId.HasValue || u.IdUsuario != excluirId.Value));
        }

        public async Task<bool> TienePedidosAsync(int idUsuario)
        {
            return await _context.Pedidos.AnyAsync(p => p.IdUsuario == idUsuario);
        }

        public async Task CrearAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
        public Task<bool> TienePedidosEnCursoAsync(int idUsuario) =>
    _context.Pedidos.AnyAsync(p =>
        (p.IdUsuario == idUsuario || p.IdRepartidor == idUsuario)
        && p.EstadoPedido != "Cancelado"
        && p.EstadoPedido != "Pagado");

        public async Task EliminarConPedidosAsync(Usuario usuario)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // Sus pedidos (ya finalizados): se borran junto con su detalle
                var propios = await _context.Pedidos
                    .Include(p => p.DetallePedidos)
                    .Where(p => p.IdUsuario == usuario.IdUsuario)
                    .ToListAsync();
                foreach (var p in propios)
                    _context.DetallePedidos.RemoveRange(p.DetallePedidos);
                _context.Pedidos.RemoveRange(propios);

                // Pedidos que llevó como repartidor: se conservan, sin repartidor
                var llevados = await _context.Pedidos
                    .Where(p => p.IdRepartidor == usuario.IdUsuario && p.IdUsuario != usuario.IdUsuario)
                    .ToListAsync();
                foreach (var p in llevados)
                    p.IdRepartidor = null;

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }

        public async Task<List<Rol>> ListarRolesActivosAsync()
        {
            return await _context.Rols
                .Where(r => r.Estado)
                .OrderBy(r => r.NombreRol)
                .ToListAsync();
        }
    }
}
