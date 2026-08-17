using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class CategoriasGasto
{
    public int IdCategoriaGasto { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
}
