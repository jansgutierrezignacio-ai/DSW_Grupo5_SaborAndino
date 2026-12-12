using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public record ResultadoCarrito(Dictionary<int, int> Carrito, string Mensaje);

   
    public interface ICarritoService
    {
        Task<List<ItemCarrito>> ObtenerItemsAsync(Dictionary<int, int> carrito);
        Task<ResultadoCarrito> AgregarAsync(Dictionary<int, int> carrito, int idPlato, int cantidad);
        Task<Dictionary<int, int>> ActualizarAsync(Dictionary<int, int> carrito, int idPlato, int cantidad);
        Dictionary<int, int> Quitar(Dictionary<int, int> carrito, int idPlato);
    }
}