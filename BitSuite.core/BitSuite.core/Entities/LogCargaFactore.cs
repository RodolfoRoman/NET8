using System;
using System.Collections.Generic;

namespace BitSuite.core.Entities;

public partial class LogCargaFactore
{
    public long LogId { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? ArchivoOrigen { get; set; }

    public string? UsuarioEjecucion { get; set; }

    public int? RegistrosInsertados { get; set; }

    public int? RegistrosActualizados { get; set; }

    public string EstadoEjecucion { get; set; } = null!;

    public string? Mensaje { get; set; }
}
