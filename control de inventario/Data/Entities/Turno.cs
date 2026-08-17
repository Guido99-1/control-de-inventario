using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Turno
{
    public int IdTurno { get; set; }

    public string Nombre { get; set; } = null!;

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public virtual ICollection<Plato> IdPlatos { get; set; } = new List<Plato>();
}
