using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class ProductoCategorium
{
    public int ProductoCategoriaId { get; set; }

    public string Nombre { get; set; } = null!;

    public int EstadoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Estado Estado { get; set; } = null!;

    public virtual ICollection<FactorCostoDetalle> FactorCostoDetalles { get; set; } = new List<FactorCostoDetalle>();

    public virtual ICollection<ProductoCategoriaDetalle> ProductoCategoriaDetalles { get; set; } = new List<ProductoCategoriaDetalle>();
}
