using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class DetalleConteoFisico
{
    public int IdDetalleConteo { get; set; }

    public int IdConteo { get; set; }

    public int IdProducto { get; set; }

    public int? IdLote { get; set; }

    public decimal CantidadSistema { get; set; }

    public decimal CantidadFisica { get; set; }

    public decimal? Diferencia { get; set; }

    public string? Observacion { get; set; }

    public virtual ConteosFisico IdConteoNavigation { get; set; } = null!;

    public virtual Lote? IdLoteNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
