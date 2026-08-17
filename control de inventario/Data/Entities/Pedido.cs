using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public DateTime FechaHora { get; set; }

    public int IdTurno { get; set; }

    public int? IdMesa { get; set; }

    public int IdMesero { get; set; }

    public int NumComensales { get; set; }

    public string TipoServicio { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public string? ClienteNombre { get; set; }

    public string? ClienteIdentificacion { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Mesa? IdMesaNavigation { get; set; }

    public virtual Usuario IdMeseroNavigation { get; set; } = null!;

    public virtual Turno IdTurnoNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
