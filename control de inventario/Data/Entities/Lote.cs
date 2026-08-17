using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Lote
{
    public int IdLote { get; set; }

    public int IdProducto { get; set; }

    public string? NumeroLote { get; set; }

    public int? IdProveedor { get; set; }

    public DateOnly? FechaFabricacion { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public DateTime FechaIngreso { get; set; }

    public decimal CantidadInicial { get; set; }

    public decimal CantidadActual { get; set; }

    public decimal CostoUnitario { get; set; }

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual ICollection<DetalleConteoFisico> DetalleConteoFisicos { get; set; } = new List<DetalleConteoFisico>();

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Proveedor? IdProveedorNavigation { get; set; }

    public virtual ICollection<InventarioUbicacion> InventarioUbicacions { get; set; } = new List<InventarioUbicacion>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();
}
