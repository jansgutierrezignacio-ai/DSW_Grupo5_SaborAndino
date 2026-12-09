using System;
using System.Collections.Generic;

namespace Grupo5_SaborAndino.Models;

public partial class Plato
{
    public int IdPlato { get; set; }

    public string NombrePlato { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public int IdCategoria { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Categorium IdCategoriaNavigation { get; set; } = null!;
}
