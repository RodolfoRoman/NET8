using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.DTO
{
    //public record ProductoDto(int ProductoId, string Codigo, string Nombre, decimal PrecioBase);
    public record ProductoDto(int Id, string Codigo, string Nombre, decimal PrecioBase);

}
