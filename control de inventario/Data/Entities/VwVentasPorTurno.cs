using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwVentasPorTurno
{
    public DateOnly? Dia { get; set; }

    public string Turno { get; set; } = null!;

    public string CategoriaPlato { get; set; } = null!;

    public string Plato { get; set; } = null!;

    public decimal? UnidadesVendidas { get; set; }

    public decimal? IngresoGenerado { get; set; }
}
