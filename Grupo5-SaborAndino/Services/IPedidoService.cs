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
        Task<List<Pedido>> ListarParaCocinaAsync();
        Task<List<Pedido>> ListarParaRepartidorAsync(int idRepartidor);
        Task<Pedido?> ObtenerCompletoAsync(int idPedido);
        Task<(bool Exito, string Mensaje)> AvanzarEstadoAsync(int idPedido);
        Task<(bool Exito, string Mensaje)> AvanzarEstadoAsync(int idPedido, string rol, int? idUsuario = null);
        Task<(bool Exito, string Mensaje)> CancelarAdminAsync(int idPedido, string? rol = null);
        Task<(bool Exito, string Mensaje)> ActualizarEstadoAsync(int idPedido, string nuevoEstado);
        Task<(bool Exito, string Mensaje)> ActualizarDatosAsync(int idPedido, string? direccion, string? telefono, int? idCliente);
        Task<(bool Exito, string Mensaje)> EliminarAsync(int idPedido);
        Task<(List<Pedido> Pedidos, Dictionary<string, int> Conteo)> BuscarAsync(string? estado, string? buscar);
        Task<Pedido?> ObtenerSeguimientoAsync(int idPedido, int idUsuario);
        Task<(List<Pedido> Pedidos, int EntregasHoy, decimal CobradoHoy)> HistorialRepartidorAsync(int idRepartidor);
    }
}