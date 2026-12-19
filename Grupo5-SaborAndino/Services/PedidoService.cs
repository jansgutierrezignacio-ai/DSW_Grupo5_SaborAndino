using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidos;
        private readonly IPlatoRepository _platos;

        public PedidoService(IPedidoRepository pedidos, IPlatoRepository platos)
        {
            _pedidos = pedidos;
            _platos = platos;
        }

        public Task<List<Pedido>> ListarAsync(int idUsuario) =>
            _pedidos.ListarAsync(idUsuario);

        public Task<Pedido?> ObtenerDeUsuarioAsync(int idPedido, int idUsuario) =>
            _pedidos.ObtenerDeUsuarioAsync(idPedido, idUsuario);

        public async Task<ResultadoPedido> CrearPedidoAsync(int idUsuario, string? direccion,
            string? telefono, Dictionary<int, int> carrito)
        {
            if (carrito.Count == 0)
                return new ResultadoPedido(null, "El carrito está vacío.");

            if (string.IsNullOrWhiteSpace(direccion))
                return new ResultadoPedido(null, "Ingrese la dirección de entrega.");

            var pedido = new Pedido
            {
                FechaPedido = DateTime.Now,
                IdUsuario = idUsuario,
                DireccionEntrega = direccion.Trim(),
                TelefonoContacto = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim(),
                EstadoPedido = "Pendiente"
            };

            foreach (var (idPlato, cantidad) in carrito)
            {
                var plato = await _platos.ObtenerPorIdAsync(idPlato);
                if (plato == null || !plato.Estado)
                    return new ResultadoPedido(null, "Un plato del carrito ya no está disponible.");
                if (cantidad < 1 || plato.Stock < cantidad)
                    return new ResultadoPedido(null, $"No hay suficiente stock de {plato.NombrePlato}.");

                pedido.DetallePedidos.Add(new DetallePedido
                {
                    IdPlato = plato.IdPlato,
                    Cantidad = cantidad,
                    PrecioUnitario = plato.Precio
                });
            }

            pedido.Total = pedido.DetallePedidos.Sum(d => d.Cantidad * d.PrecioUnitario);

            try
            {
                await _pedidos.GuardarConStockAsync(pedido);
            }
            catch (InvalidOperationException ex)
            {
                return new ResultadoPedido(null, ex.Message);
            }

            return new ResultadoPedido(pedido.IdPedido, null);
        }

        public async Task<(bool Exito, string Mensaje)> CancelarAsync(int idPedido, int idUsuario)
        {
            var pedido = await _pedidos.ObtenerConDetalleAsync(idPedido, idUsuario);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            if (pedido.EstadoPedido != "Pendiente")
                return (false, $"No se puede cancelar un pedido en estado {pedido.EstadoPedido}.");

            await _pedidos.CancelarConStockAsync(pedido);
            return (true, $"Pedido #{idPedido} cancelado.");
        }

        // Orden en que se atiende un pedido
        private static readonly string[] Flujo =
            { "Pendiente", "En Preparación", "Listo", "En camino", "Entregado", "Pagado" };

        public Task<List<Pedido>> ListarTodosAsync(string? estado) =>
            _pedidos.ListarTodosAsync(estado);

        public Task<List<Pedido>> ListarParaCocinaAsync() =>
            _pedidos.ListarParaCocinaAsync();

        public Task<List<Pedido>> ListarParaRepartidorAsync(int idRepartidor) =>
            _pedidos.ListarParaRepartidorAsync(idRepartidor);

        public Task<Pedido?> ObtenerCompletoAsync(int idPedido) =>
            _pedidos.ObtenerCompletoAsync(idPedido);

        public async Task<(bool Exito, string Mensaje)> AvanzarEstadoAsync(int idPedido)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            var posicion = Array.IndexOf(Flujo, pedido.EstadoPedido);
            if (posicion < 0 || posicion == Flujo.Length - 1)
                return (false, $"Un pedido {pedido.EstadoPedido} ya no se puede avanzar.");

            var siguiente = Flujo[posicion + 1];
            await _pedidos.CambiarEstadoAsync(pedido, siguiente);
            return (true, $"Pedido #{idPedido} pasó a {siguiente}.");
        }

        // Desde qué estados puede avanzar cada rol
        private static readonly Dictionary<string, string[]> AvanceDeRol = new()
        {
            ["Administrador"] = new[] { "Pendiente", "En Preparación", "Listo", "En camino", "Entregado" },
            ["Restaurante"] = new[] { "Pendiente", "En Preparación" },
            ["Repartidor"] = new[] { "Listo", "En camino", "Entregado" }
        };

        public async Task<(bool Exito, string Mensaje)> AvanzarEstadoAsync(int idPedido, string rol, int? idUsuario = null)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            if (!AvanceDeRol.TryGetValue(rol, out var permitidos) || !permitidos.Contains(pedido.EstadoPedido))
                return (false, $"Tu rol no puede avanzar un pedido en estado {pedido.EstadoPedido}.");

            if (rol == "Repartidor")
            {
                if (idUsuario == null)
                    return (false, "No se pudo identificar al repartidor.");

                if (pedido.EstadoPedido == "Listo")
                    pedido.IdRepartidor = idUsuario;               // el repartidor toma el pedido
                else if (pedido.IdRepartidor != idUsuario)
                    return (false, "Este pedido lo lleva otro repartidor.");
            }

            return await AvanzarEstadoAsync(idPedido);
        }

        // Cancelar: el Restaurante solo puede mientras esté Pendiente; el Administrador también en preparación.
        public async Task<(bool Exito, string Mensaje)> CancelarAdminAsync(int idPedido, string? rol = null)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            if (rol == "Restaurante" && pedido.EstadoPedido != "Pendiente")
                return (false, "Una vez en preparación el pedido ya no se puede cancelar.");

            if (pedido.EstadoPedido != "Pendiente" && pedido.EstadoPedido != "En Preparación")
                return (false, $"No se puede cancelar un pedido {pedido.EstadoPedido}.");

            await _pedidos.CancelarConStockAsync(pedido);
            return (true, $"Pedido #{idPedido} cancelado.");
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarEstadoAsync(int idPedido, string nuevoEstado)
        {
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                return (false, "El estado es obligatorio.");

            var estadoLimpio = nuevoEstado.Trim();
            var estadosValidos = new[] { "Pendiente", "En Preparación", "Listo", "En camino", "Entregado", "Pagado", "Cancelado" };
            var estadoCanonico = estadosValidos.FirstOrDefault(e => e.Equals(estadoLimpio, StringComparison.OrdinalIgnoreCase));
            if (estadoCanonico == null)
                return (false, $"Estado inválido. Valores permitidos: {string.Join(", ", estadosValidos)}.");

            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            if (estadoCanonico == "Cancelado")
                return await CancelarAdminAsync(idPedido);

            if (pedido.EstadoPedido == "Cancelado")
                return (false, "No se puede cambiar el estado de un pedido cancelado.");

            await _pedidos.CambiarEstadoAsync(pedido, estadoCanonico);
            return (true, $"Pedido #{idPedido} actualizado a {estadoCanonico}.");
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarDatosAsync(int idPedido, string? direccion,
            string? telefono, int? idCliente)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            if (direccion != null)
            {
                if (string.IsNullOrWhiteSpace(direccion))
                    return (false, "La dirección de entrega no puede estar vacía.");
                pedido.DireccionEntrega = direccion.Trim();
            }

            if (telefono != null)
                pedido.TelefonoContacto = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();

            if (idCliente.HasValue)
                pedido.IdCliente = idCliente.Value > 0 ? idCliente.Value : null;

            await _pedidos.GuardarCambiosAsync();
            return (true, $"Pedido #{idPedido} actualizado.");
        }

        // Al eliminar se devuelve el stock solo si el pedido aún no fue entregado/pagado ni cancelado.
        public async Task<(bool Exito, string Mensaje)> EliminarAsync(int idPedido)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return (false, "Pedido no encontrado.");

            var restaurarStock = pedido.EstadoPedido == "Pendiente" || pedido.EstadoPedido == "En Preparación";
            await _pedidos.EliminarAsync(pedido, restaurarStock);
            return (true, $"Pedido #{idPedido} eliminado.");
        }
        public Task<Pedido?> ObtenerSeguimientoAsync(int idPedido, int idUsuario) =>
    _pedidos.ObtenerSeguimientoAsync(idPedido, idUsuario);

        public async Task<(List<Pedido> Pedidos, int EntregasHoy, decimal CobradoHoy)> HistorialRepartidorAsync(int idRepartidor)
        {
            var lista = await _pedidos.ListarHistorialRepartidorAsync(idRepartidor);
            var hoy = lista.Where(p => p.FechaPedido.Date == DateTime.Today).ToList();
            return (lista, hoy.Count, hoy.Sum(p => p.Total));
        }

        public async Task<(List<Pedido> Pedidos, Dictionary<string, int> Conteo)> BuscarAsync(string? estado, string? buscar)
        {
            var todos = await _pedidos.ListarTodosAsync(null);
            var conteo = todos.GroupBy(p => p.EstadoPedido).ToDictionary(g => g.Key, g => g.Count());

            IEnumerable<Pedido> lista = todos;

            if (!string.IsNullOrWhiteSpace(estado))
                lista = lista.Where(p => p.EstadoPedido == estado);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var t = buscar.Trim().TrimStart('#');
                lista = lista.Where(p =>
                    p.IdPedido.ToString() == t
                    || $"{p.IdUsuarioNavigation.Nombres} {p.IdUsuarioNavigation.Apellidos}".Contains(t, StringComparison.OrdinalIgnoreCase)
                    || (p.TelefonoContacto ?? "").Contains(t)
                    || (p.DireccionEntrega ?? "").Contains(t, StringComparison.OrdinalIgnoreCase));
            }

            return (lista.ToList(), conteo);
        }
    }
}