using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwStockProduccion
{
    public string Insumo { get; set; } = null!;

    public string Ubicacion { get; set; } = null!;

    public decimal? StockActual { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal? PuntoReorden { get; set; }
}
