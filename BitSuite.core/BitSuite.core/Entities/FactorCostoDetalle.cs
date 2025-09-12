using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class FactorCostoDetalle
{
    public int FactorCostoDetalleId { get; set; }

    public int FactorCostoId { get; set; }

    public int? ProductoId { get; set; }

    public int? ProductoCategoriaId { get; set; }

    public string TipoAplicacion { get; set; } = null!;

    public decimal? Porcentaje { get; set; }

    public decimal? MontoFijo { get; set; }

    public int Prioridad { get; set; }

    public string? Observaciones { get; set; }

    public int EstadoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string? UsuarioCrea { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModifica { get; set; }

    public virtual Estado Estado { get; set; } = null!;

    public virtual FactorCosto FactorCosto { get; set; } = null!;

    public virtual Producto? Producto { get; set; }

    public virtual ProductoCategorium? ProductoCategoria { get; set; }
}
