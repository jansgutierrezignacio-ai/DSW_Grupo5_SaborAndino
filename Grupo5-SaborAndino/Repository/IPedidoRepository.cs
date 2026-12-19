using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IPedidoRepository
    {
        
        Task<List<Pedido>> ListarAsync(int? idUsuario);
        Task<Pedido?> ObtenerDeUsuarioAsync(int idPedido, int idUsuario);
        Task GuardarConStockAsync(Pedido pedido);
        Task<Pedido?> ObtenerConDetalleAsync(int idPedido, int? idUsuario);
        Task CancelarConStockAsync(Pedido pedido);
        Task<List<Pedido>> ListarTodosAsync(string? estado);
        Task<List<Pedido>> ListarParaCocinaAsync();
        Task<Pedido?> ObtenerCompletoAsync(int idPedido);
        Task CambiarEstadoAsync(Pedido pedido, string nuevoEstado);
        Task GuardarCambiosAsync();
        Task EliminarAsync(Pedido pedido, bool restaurarStock);
        Task<List<Pedido>> ListarParaRepartidorAsync(int idRepartidor);
        Task<Pedido?> ObtenerSeguimientoAsync(int idPedido, int idUsuario);
        Task<List<Pedido>> ListarHistorialRepartidorAsync(int idRepartidor);

    }
}