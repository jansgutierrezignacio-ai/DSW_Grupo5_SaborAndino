using System;
using System.Collections.Generic;

namespace Grupo5_SaborAndino.Models;

public partial class Mesa
{
    public int IdMesa { get; set; }

    public string NumeroMesa { get; set; } = null!;

    public int Capacidad { get; set; }

    public string EstadoMesa { get; set; } = null!;

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
