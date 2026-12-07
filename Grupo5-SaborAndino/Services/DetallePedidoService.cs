using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class DetallePedidoService : IDetallePedidoService
    {
        private readonly IDetallePedidoRepository _repository;

        public DetallePedidoService(IDetallePedidoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DetallePedido>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<DetallePedido?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<List<Pedido>> ListarPedidosAsync()
        {
            return await _repository.ListarPedidosAsync();
        }

        public async Task<List<Plato>> ListarPlatosAsync()
        {
            return await _repository.ListarPlatosAsync();
        }

        public async Task<(bool Exito, string? Campo, string? Error)> CrearAsync(DetallePedido detalle)
        {
            if (detalle.Cantidad <= 0)
                return (false, "Cantidad", "La cantidad debe ser mayor que cero.");

            var plato = await _repository.ObtenerPlatoPorIdAsync(detalle.IdPlato);
            if (plato == null)
                return (false, "IdPlato", "Seleccione un plato válido.");

            detalle.PrecioUnitario = plato.Precio;
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            await _repository.CrearAsync(detalle);
            await _repository.RecalcularTotalPedidoAsync(detalle.IdPedido);
            return (true, null, null);
        }

        public async Task<(bool Exito, string? Campo, string? Error)> ActualizarAsync(DetallePedido detalle)
        {
            if (detalle.Cantidad <= 0)
                return (false, "Cantidad", "La cantidad debe ser mayor que cero.");

            var detalleDb = await _repository.ObtenerPorIdAsync(detalle.IdDetalle);
            if (detalleDb == null)
                return (false, "", "Detalle de pedido no encontrado.");

            var plato = await _repository.ObtenerPlatoPorIdAsync(detalle.IdPlato);
            if (plato == null)
                return (false, "IdPlato", "Seleccione un plato válido.");

            int pedidoAnterior = detalleDb.IdPedido;

            detalleDb.IdPedido = detalle.IdPedido;
            detalleDb.IdPlato = detalle.IdPlato;
            detalleDb.Cantidad = detalle.Cantidad;
            detalleDb.PrecioUnitario = plato.Precio;
            detalleDb.Subtotal = detalle.Cantidad * plato.Precio;

            await _repository.ActualizarAsync(detalleDb);
            await _repository.RecalcularTotalPedidoAsync(detalleDb.IdPedido);

            if (pedidoAnterior != detalleDb.IdPedido)
                await _repository.RecalcularTotalPedidoAsync(pedidoAnterior);

            return (true, null, null);
        }

        public async Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id)
        {
            var detalle = await _repository.ObtenerPorIdAsync(id);
            if (detalle == null)
                return (false, "Detalle de pedido no encontrado.", "danger");

            int idPedido = detalle.IdPedido;
            await _repository.EliminarAsync(detalle);
            await _repository.RecalcularTotalPedidoAsync(idPedido);

            return (true, "Detalle de pedido eliminado correctamente.", "success");
        }
    }
}