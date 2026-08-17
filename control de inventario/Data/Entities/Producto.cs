using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string CodigoSku { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdCategoriaInsumo { get; set; }

    public int IdUnidadMedida { get; set; }

    public int? IdProveedorPrincipal { get; set; }

    public bool EsPerecedero { get; set; }

    public bool RequiereRefrigeracion { get; set; }

    public int? VidaUtilDias { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal? StockMaximo { get; set; }

    public decimal? PuntoReorden { get; set; }

    public decimal CostoPromedio { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual ICollection<DetalleConteoFisico> DetalleConteoFisicos { get; set; } = new List<DetalleConteoFisico>();

    public virtual CategoriasInsumo IdCategoriaInsumoNavigation { get; set; } = null!;

    public virtual Proveedor? IdProveedorPrincipalNavigation { get; set; }

    public virtual UnidadMedida IdUnidadMedidaNavigation { get; set; } = null!;

    public virtual ICollection<InventarioUbicacion> InventarioUbicacions { get; set; } = new List<InventarioUbicacion>();

    public virtual ICollection<Lote> Lotes { get; set; } = new List<Lote>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<PlatoIngrediente> PlatoIngredientes { get; set; } = new List<PlatoIngrediente>();
}
