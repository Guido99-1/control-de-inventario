using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class PlatoIngrediente
{
    public int IdPlatoIngrediente { get; set; }

    public int IdPlato { get; set; }

    public int IdProducto { get; set; }

    public decimal CantidadRequerida { get; set; }

    public int IdUnidadMedida { get; set; }

    public virtual Plato IdPlatoNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual UnidadMedida IdUnidadMedidaNavigation { get; set; } = null!;
}
