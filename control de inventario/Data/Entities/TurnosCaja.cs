using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class TurnosCaja
{
    public int IdTurnoCaja { get; set; }

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal MontoApertura { get; set; }

    public decimal? MontoCierreSistema { get; set; }

    public decimal? MontoCierreReal { get; set; }

    public decimal? Diferencia { get; set; }

    public int IdUsuarioResponsable { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Usuario IdUsuarioResponsableNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
