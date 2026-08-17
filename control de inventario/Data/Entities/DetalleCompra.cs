using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class DetalleCompra
{
    public int IdDetalleCompra { get; set; }

    public int IdCompra { get; set; }

    public int IdProducto { get; set; }

    public decimal CantidadPedida { get; set; }

    public decimal CantidadRecibida { get; set; }

    public decimal CostoUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public int? IdLoteGenerado { get; set; }

    public virtual Compra IdCompraNavigation { get; set; } = null!;

    public virtual Lote? IdLoteGeneradoNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
