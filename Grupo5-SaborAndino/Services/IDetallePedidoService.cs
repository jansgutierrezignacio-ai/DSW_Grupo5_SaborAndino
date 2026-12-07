using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface IDetallePedidoService
    {
        Task<List<DetallePedido>> ListarAsync();
        Task<DetallePedido?> ObtenerPorIdAsync(int id);
        Task<List<Pedido>> ListarPedidosAsync();
        Task<List<Plato>> ListarPlatosAsync();
        Task<(bool Exito, string? Campo, string? Error)> CrearAsync(DetallePedido detalle);
        Task<(bool Exito, string? Campo, string? Error)> ActualizarAsync(DetallePedido detalle);
        Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id);
    }
}