using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.DTO
{
    public class ProductCreateDto
    {
        [Required]
        public string Codigo { get; set; } =string.Empty;
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string? UnidadMedida { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PrecioBase { get; set; }
        
        public int EstadoId { get; set; }

    }
}
