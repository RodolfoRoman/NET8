
using BitSuite.core.DTO;
using BitSuite.core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.Services
{
    public class ProductoService: IProductoService
    {
        private readonly Repositories.IProductoRepository _productoRepository;

        public ProductoService(Repositories.IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public async Task<List<DTO.ProductoDto>> GetAllProductosAsync()
        {
            var data = await _productoRepository.GetAllProductosAsync();
            return data.Select(p => new ProductoDto(
                p.ProductoId,
                p.Codigo ?? "",
                p.Nombre ?? "",
                p.PrecioBase
            )).ToList();
            /*return data.Select(p => new ProductoDto(
                p.ProductoId,
                p.Codigo ?? "",
                p.Nombre ?? "",
                p.PrecioBase
            )).ToList();*/
        }


        public async Task<ProductoDto> AddAsync(ProductCreateDto dto)
        {
            var entity = new Producto
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                UnidadMedida = dto.UnidadMedida,
                PrecioBase = dto.PrecioBase,
                EstadoId = dto.EstadoId,
                FechaCreacion = DateTime.Now,
                UsuarioCrea = "system"
            };

            var saved = await _productoRepository.AddAsync(entity);

            return new ProductoDto(
                saved.ProductoId,
                saved.Codigo,
                saved.Nombre,
                saved.PrecioBase
            );
        }
    }
}
