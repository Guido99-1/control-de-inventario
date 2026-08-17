using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Mesa
{
    public int IdMesa { get; set; }

    public string Numero { get; set; } = null!;

    public int Capacidad { get; set; }

    public string? Zona { get; set; }

    public bool Activo { get; set; }

    public string Estado { get; set; } = "libre";

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
