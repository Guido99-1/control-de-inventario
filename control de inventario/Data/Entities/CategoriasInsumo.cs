using System;
using System.Collections.Generic;

namespace control_de_inventario.Data.Entities;

public partial class CategoriasInsumo
{
    public int IdCategoriaInsumo { get; set; }

    public int? IdCategoriaPadre { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual CategoriasInsumo? IdCategoriaPadreNavigation { get; set; }

    public virtual ICollection<CategoriasInsumo> InverseIdCategoriaPadreNavigation { get; set; } = new List<CategoriasInsumo>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
