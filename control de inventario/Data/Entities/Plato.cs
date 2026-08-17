using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class Plato
{
    public int IdPlato { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdCategoriaPlato { get; set; }

    public string? Descripcion { get; set; }

    public decimal PrecioVenta { get; set; }

    public int? TiempoPreparacionMin { get; set; }

    public string? ImagenUrl { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual CategoriasPlato IdCategoriaPlatoNavigation { get; set; } = null!;

    public virtual ICollection<PlatoIngrediente> PlatoIngredientes { get; set; } = new List<PlatoIngrediente>();

    public virtual ICollection<Turno> IdTurnos { get; set; } = new List<Turno>();
}
