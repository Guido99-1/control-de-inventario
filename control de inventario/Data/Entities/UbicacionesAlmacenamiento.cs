using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class UbicacionesAlmacenamiento
{
    public int IdUbicacion { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public decimal? TemperaturaMinC { get; set; }

    public decimal? TemperaturaMaxC { get; set; }

    public int? CapacidadUnidades { get; set; }

    public int? IdResponsable { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ConteosFisico> ConteosFisicos { get; set; } = new List<ConteosFisico>();

    public virtual Usuario? IdResponsableNavigation { get; set; }

    public virtual ICollection<InventarioUbicacion> InventarioUbicacions { get; set; } = new List<InventarioUbicacion>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdUbicacionDestinoNavigations { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdUbicacionOrigenNavigations { get; set; } = new List<MovimientosInventario>();
}
