using BitSuite.core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using BitSuite.core.Entities;
    public interface IProductoRepository
    {

        Task<List<Producto>> GetAllProductosAsync();
        Task<Producto> AddAsync(Producto entity);
    }
}
