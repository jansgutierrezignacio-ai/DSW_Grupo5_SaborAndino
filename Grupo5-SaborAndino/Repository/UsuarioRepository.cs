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

        public async Task<List<Rol>> ListarRolesActivosAsync()
        {
            return await _context.Rols
                .Where(r => r.Estado)
                .OrderBy(r => r.NombreRol)
                .ToListAsync();
        }
    }
}
