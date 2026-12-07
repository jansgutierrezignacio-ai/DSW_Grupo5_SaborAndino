using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ListarAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteDocumentoAsync(string numeroDocumento, int? excluirId = null);
        Task<bool> TienePedidosAsync(int idCliente);
        Task CrearAsync(Cliente cliente);
        Task ActualizarAsync(Cliente cliente);
        Task EliminarAsync(Cliente cliente);
    }
}