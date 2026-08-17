using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class DetallePedido
{
    public int IdDetallePedido { get; set; }

    public int IdPedido { get; set; }

    public int IdPlato { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public string EstadoItem { get; set; } = null!;

    public int? IdUsuarioPrepara { get; set; }

    public string? Observacion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    public virtual Plato IdPlatoNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioPreparaNavigation { get; set; }
}
