using System;
using System.Collections.Generic;

namespace Grupo5_SaborAndino.Models;

public partial class Categorium
{
    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<Plato> Platos { get; set; } = new List<Plato>();
}
