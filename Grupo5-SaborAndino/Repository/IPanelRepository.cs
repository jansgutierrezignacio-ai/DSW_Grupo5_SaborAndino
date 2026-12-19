using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IPanelRepository
    {
        Task<int> ContarPedidosDesdeAsync(DateTime desde);
        Task<decimal> SumarCobradoDesdeAsync(DateTime desde);
        Task<Dictionary<string, int>> ContarPedidosPorEstadoAsync();
        Task<int> ContarClientesAsync();
        Task<List<Pedido>> UltimosPedidosAsync(int cantidad);
        Task<List<PlatoVendido>> PlatosMasVendidosAsync(int cantidad);
    }
}