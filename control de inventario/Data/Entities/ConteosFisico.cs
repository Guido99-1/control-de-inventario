using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class ConteosFisico
{
    public int IdConteo { get; set; }

    public DateOnly FechaConteo { get; set; }

    public int IdUbicacion { get; set; }

    public int IdUsuarioResponsable { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<DetalleConteoFisico> DetalleConteoFisicos { get; set; } = new List<DetalleConteoFisico>();

    public virtual UbicacionesAlmacenamiento IdUbicacionNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioResponsableNavigation { get; set; } = null!;
}
