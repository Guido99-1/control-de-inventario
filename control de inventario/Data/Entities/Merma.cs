using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Merma
{
    public int IdMerma { get; set; }

    public int IdMovimiento { get; set; }

    public string Motivo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? ValorPerdida { get; set; }

    public virtual MovimientosInventario IdMovimientoNavigation { get; set; } = null!;
}
