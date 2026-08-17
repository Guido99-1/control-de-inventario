using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class UnidadMedida
{
    public int IdUnidad { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<PlatoIngrediente> PlatoIngredientes { get; set; } = new List<PlatoIngrediente>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
