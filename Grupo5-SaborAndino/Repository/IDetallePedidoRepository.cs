using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IDetallePedidoRepository
    {
        Task<List<DetallePedido>> ListarAsync();
        Task<DetallePedido?> ObtenerPorIdAsync(int id);
        Task<List<Pedido>> ListarPedidosAsync();
        Task<List<Plato>> ListarPlatosAsync();
        Task<Plato?> ObtenerPlatoPorIdAsync(int idPlato);
        Task CrearAsync(DetallePedido detalle);
        Task ActualizarAsync(DetallePedido detalle);
        Task EliminarAsync(DetallePedido detalle);
        Task RecalcularTotalPedidoAsync(int idPedido);
    }
}