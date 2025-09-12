using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class FactorCosto
{
    public int FactorCostoId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public DateOnly VigenciaDesde { get; set; }

    public DateOnly? VigenciaHasta { get; set; }

    public int EstadoId { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string? UsuarioCrea { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModifica { get; set; }

    public virtual Estado Estado { get; set; } = null!;

    public virtual ICollection<FactorCostoDetalle> FactorCostoDetalles { get; set; } = new List<FactorCostoDetalle>();
}
