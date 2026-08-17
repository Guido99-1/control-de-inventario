using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Pago
{
    public int IdPago { get; set; }

    public int IdPedido { get; set; }

    public string MetodoPago { get; set; } = null!;

    public decimal Monto { get; set; }

    public DateTime FechaPago { get; set; }

    public int IdUsuarioCajero { get; set; }

    public int? IdTurnoCaja { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    public virtual TurnosCaja? IdTurnoCajaNavigation { get; set; }

    public virtual Usuario IdUsuarioCajeroNavigation { get; set; } = null!;
}
