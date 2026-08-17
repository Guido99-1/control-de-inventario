using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwIngresosDia
{
    public DateOnly? Dia { get; set; }

    public decimal? Ingresos { get; set; }
}
