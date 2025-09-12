using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class Estado
{
    public int EstadoId { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<FactorCostoDetalle> FactorCostoDetalles { get; set; } = new List<FactorCostoDetalle>();

    public virtual ICollection<FactorCosto> FactorCostos { get; set; } = new List<FactorCosto>();

    public virtual ICollection<ProductoCategorium> ProductoCategoria { get; set; } = new List<ProductoCategorium>();

    public virtual ICollection<ProductoEmpresa> ProductoEmpresas { get; set; } = new List<ProductoEmpresa>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
