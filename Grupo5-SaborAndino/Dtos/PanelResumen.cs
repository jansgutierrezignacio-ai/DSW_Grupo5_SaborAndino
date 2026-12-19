using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Dtos
{
    public class PlatoVendido
    {
        public string Plato { get; set; } = "";
        public int Cantidad { get; set; }
    }

    public class PanelResumen
    {
        public int PedidosHoy { get; set; }
        public decimal VentasHoy { get; set; }
        public int PedidosEnCurso { get; set; }
        public int ClientesRegistrados { get; set; }
        public Dictionary<string, int> PedidosPorEstado { get; set; } = new();
        public List<PlatoVendido> PlatosTop { get; set; } = new();
        public List<Pedido> UltimosPedidos { get; set; } = new();
    }
}