using BitSuite.core.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitSuite.core.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using BitSuite.core.Entities;
    using BitSuite.core.Data;


    public class ProductoRepository:IProductoRepository
    {
        private readonly TestContext _context;


        public ProductoRepository(TestContext context)
        {
            _context = context;

        }

        public Task<List<Entities.Producto>> GetAllProductosAsync()
        {
            return _context.Productos.AsNoTracking().ToListAsync();
        }

        public async Task<Producto> AddAsync(Producto entity)
        {
            var result = await _context.Productos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }
    }
}
