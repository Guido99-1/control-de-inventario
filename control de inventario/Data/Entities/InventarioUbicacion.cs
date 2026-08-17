using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class InventarioUbicacion
{
    public int IdInventario { get; set; }

    public int IdProducto { get; set; }

    public int IdUbicacion { get; set; }

    public int? IdLote { get; set; }

    public decimal CantidadActual { get; set; }

    public DateTime FechaUltimaActualizacion { get; set; }

    public virtual Lote? IdLoteNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual UbicacionesAlmacenamiento IdUbicacionNavigation { get; set; } = null!;
}
