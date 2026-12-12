using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    
    public record ResultadoPedido(int? IdPedido, string? Error);

    public interface IPedidoService
    {
        Task<List<Pedido>> ListarAsync(int idUsuario);
        
        Task<Pedido?> ObtenerDeUsuarioAsync(int idPedido, int idUsuario);
        Task<ResultadoPedido> CrearPedidoAsync(int idUsuario, string? direccion, string? telefono,
                                               Dictionary<int, int> carrito);
        Task<(bool Exito, string Mensaje)> CancelarAsync(int idPedido, int idUsuario);
        Task<List<Pedido>> ListarTodosAsync(string? estado);
        Task<Pedido?> ObtenerCompletoAsync(int idPedido);
        Task<(bool Exito, string Mensaje)> AvanzarEstadoAsync(int idPedido);
        Task<(bool Exito, string Mensaje)> CancelarAdminAsync(int idPedido);
        Task<(List<Pedido> Pedidos, Dictionary<string, int> Conteo)> BuscarAsync(string? estado, string? buscar);
    }
}