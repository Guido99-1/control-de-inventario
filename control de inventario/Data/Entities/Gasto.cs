using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Gasto
{
    public int IdGasto { get; set; }

    public int IdCategoriaGasto { get; set; }

    public DateOnly FechaGasto { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Monto { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdCompra { get; set; }

    public string? MetodoPago { get; set; }

    public string? ComprobanteUrl { get; set; }

    public int IdUsuarioRegistro { get; set; }

    public virtual CategoriasGasto IdCategoriaGastoNavigation { get; set; } = null!;

    public virtual Compra? IdCompraNavigation { get; set; }

    public virtual Proveedor? IdProveedorNavigation { get; set; }

    public virtual Usuario IdUsuarioRegistroNavigation { get; set; } = null!;
}
