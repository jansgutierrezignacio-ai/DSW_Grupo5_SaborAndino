using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class PanelService : IPanelService
    {
        private static readonly string[] EstadosEnCurso =
            { "Pendiente", "En Preparación", "Listo", "En camino", "Entregado" };

        private readonly IPanelRepository _repository;
        public PanelService(IPanelRepository repository) => _repository = repository;

        public async Task<PanelResumen> ObtenerResumenAsync()
        {
            var hoy = DateTime.Today;
            var porEstado = await _repository.ContarPedidosPorEstadoAsync();

            return new PanelResumen
            {
                PedidosHoy = await _repository.ContarPedidosDesdeAsync(hoy),
                VentasHoy = await _repository.SumarCobradoDesdeAsync(hoy),
                PedidosEnCurso = EstadosEnCurso.Sum(e => porEstado.GetValueOrDefault(e)),
                ClientesRegistrados = await _repository.ContarClientesAsync(),
                PedidosPorEstado = porEstado,
                PlatosTop = await _repository.PlatosMasVendidosAsync(5),
                UltimosPedidos = await _repository.UltimosPedidosAsync(5)
            };
        }
    }
}