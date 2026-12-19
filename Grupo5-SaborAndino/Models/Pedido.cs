using System;
using System.Collections.Generic;

namespace Grupo5_SaborAndino.Models;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public DateTime FechaPedido { get; set; }

    public int IdUsuario { get; set; }

    public int? IdCliente { get; set; }

    public decimal Total { get; set; }

    public string EstadoPedido { get; set; } = null!;

    public string? DireccionEntrega { get; set; }

    public string? TelefonoContacto { get; set; }

    public int? IdRepartidor { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual Usuario? IdRepartidorNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}