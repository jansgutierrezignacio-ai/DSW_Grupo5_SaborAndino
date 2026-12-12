using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class CarritoService : ICarritoService
    {
        private readonly IPlatoRepository _platos;
        public CarritoService(IPlatoRepository platos) => _platos = platos;

        // Arma los items con datos actuales de la base; ignora platos inactivos o sin stock
        public async Task<List<ItemCarrito>> ObtenerItemsAsync(Dictionary<int, int> carrito)
        {
            var items = new List<ItemCarrito>();
            foreach (var (idPlato, cantidad) in carrito)
            {
                var plato = await _platos.ObtenerPorIdAsync(idPlato);
                if (plato != null && plato.Estado && plato.Stock > 0)
                    items.Add(new ItemCarrito { Plato = plato, Cantidad = Math.Min(cantidad, plato.Stock) });
            }
            return items;
        }

        public async Task<ResultadoCarrito> AgregarAsync(Dictionary<int, int> carrito, int idPlato, int cantidad)
        {
            var plato = await _platos.ObtenerPorIdAsync(idPlato);
            if (plato == null || !plato.Estado || plato.Stock <= 0)
                return new ResultadoCarrito(carrito, "Ese plato no está disponible.");

            carrito.TryGetValue(idPlato, out var actual);
            var nueva = Math.Max(1, cantidad) + actual;
            string mensaje;

            if (nueva > plato.Stock)
            {
                nueva = plato.Stock;
                mensaje = $"Solo hay {plato.Stock} disponibles de {plato.NombrePlato}.";
            }
            else
            {
                mensaje = $"{plato.NombrePlato} agregado al carrito.";
            }

            carrito[idPlato] = nueva;
            return new ResultadoCarrito(carrito, mensaje);
        }

        public async Task<Dictionary<int, int>> ActualizarAsync(Dictionary<int, int> carrito, int idPlato, int cantidad)
        {
            var plato = await _platos.ObtenerPorIdAsync(idPlato);

            if (plato == null || cantidad < 1) carrito.Remove(idPlato);
            else carrito[idPlato] = Math.Min(cantidad, plato.Stock);

            return carrito;
        }

        public Dictionary<int, int> Quitar(Dictionary<int, int> carrito, int idPlato)
        {
            carrito.Remove(idPlato);
            return carrito;
        }
    }
}