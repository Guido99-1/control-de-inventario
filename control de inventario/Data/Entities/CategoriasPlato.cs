using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class CategoriasPlato
{
    public int IdCategoriaPlato { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Plato> Platos { get; set; } = new List<Plato>();
}
