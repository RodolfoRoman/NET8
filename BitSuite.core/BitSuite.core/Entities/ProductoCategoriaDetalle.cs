using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class ProductoCategoriaDetalle
{
    public int ProductoCategoriaId { get; set; }

    public int ProductoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual ProductoCategorium ProductoCategoria { get; set; } = null!;
}
