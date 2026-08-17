using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwResumenFinancieroDiario
{
    public DateOnly? Dia { get; set; }

    public decimal? Ingresos { get; set; }

    public decimal? Egresos { get; set; }

    public decimal? UtilidadNeta { get; set; }
}
