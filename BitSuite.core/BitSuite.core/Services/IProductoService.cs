using BitSuite.core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.Services
{
    public interface IProductoService
    {
        Task<List<ProductoDto>> GetAllProductosAsync();

        Task<DTO.ProductoDto> AddAsync(DTO.ProductCreateDto dto);
    }
}
