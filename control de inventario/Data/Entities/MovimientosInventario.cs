using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class MovimientosInventario
{
    public int IdMovimiento { get; set; }

    public int IdProducto { get; set; }

    public int? IdLote { get; set; }

    public int? IdUbicacionOrigen { get; set; }

    public int? IdUbicacionDestino { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal? CostoUnitario { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public int IdUsuarioResponsable { get; set; }

    public int? IdReferencia { get; set; }

    public string? Observacion { get; set; }

    public virtual Lote? IdLoteNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual UbicacionesAlmacenamiento? IdUbicacionDestinoNavigation { get; set; }

    public virtual UbicacionesAlmacenamiento? IdUbicacionOrigenNavigation { get; set; }

    public virtual Usuario IdUsuarioResponsableNavigation { get; set; } = null!;

    public virtual ICollection<Merma> Mermas { get; set; } = new List<Merma>();
}
