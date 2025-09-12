using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? UnidadMedida { get; set; }

    public decimal PrecioBase { get; set; }

    public int EstadoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string? UsuarioCrea { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModifica { get; set; }

    public virtual Estado Estado { get; set; } = null!;

    public virtual ICollection<FactorCostoDetalle> FactorCostoDetalles { get; set; } = new List<FactorCostoDetalle>();

    public virtual ICollection<ProductoCategoriaDetalle> ProductoCategoriaDetalles { get; set; } = new List<ProductoCategoriaDetalle>();

    public virtual ICollection<ProductoEmpresa> ProductoEmpresas { get; set; } = new List<ProductoEmpresa>();
}
