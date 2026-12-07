using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SaborAndinoContext _context;

        public ClienteRepository(SaborAndinoContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ListarAsync()
        {
            return await _context.Clientes
                .OrderBy(c => c.IdCliente)
                .ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<bool> ExisteDocumentoAsync(string numeroDocumento, int? excluirId = null)
        {
            return await _context.Clientes.AnyAsync(c =>
                c.NumeroDocumento == numeroDocumento &&
                (!excluirId.HasValue || c.IdCliente != excluirId.Value));
        }

        public async Task<bool> TienePedidosAsync(int idCliente)
        {
            return await _context.Pedidos.AnyAsync(p => p.IdCliente == idCliente);
        }

        public async Task CrearAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }
}