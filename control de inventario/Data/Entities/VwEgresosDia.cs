using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class VwEgresosDia
{
    public DateOnly Dia { get; set; }

    public decimal? Egresos { get; set; }
}
