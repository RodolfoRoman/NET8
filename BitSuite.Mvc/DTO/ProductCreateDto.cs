using System.ComponentModel.DataAnnotations;

namespace BitSuite.Mvc.DTO
{
    public class ProductCreateDto
    {
        [Required]
        public string Codigo { get; set; } = string.Empty;
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string? UnidadMedida { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PrecioBase { get; set; }

        public int EstadoId { get; set; }

    }
}
