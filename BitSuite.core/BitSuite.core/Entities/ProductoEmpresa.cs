using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class ProductoEmpresa
{
    public int ProductoEmpresaId { get; set; }

    public int ProductoId { get; set; }

    public int EmpresaId { get; set; }

    public string? NombreEmpresa { get; set; }

    public string? CodigoExterno { get; set; }

    public decimal? PrecioEmpresa { get; set; }

    public int EstadoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Estado Estado { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
