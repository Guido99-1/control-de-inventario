using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwCostoPlato
{
    public int IdPlato { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PrecioVenta { get; set; }

    public decimal? CostoIngredientes { get; set; }

    public decimal? MargenEstimado { get; set; }
}
