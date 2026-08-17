using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwAlertasStockBajo
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal? StockTotal { get; set; }

    public decimal? PuntoReorden { get; set; }
}
