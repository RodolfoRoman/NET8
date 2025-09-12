using BitSuite.core.DTO;
using BitSuite.core.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BitSuite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _svc;

        public ProductosController(IProductoService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        public async Task<ActionResult< IEnumerable<ProductoDto>>> Get()
            => Ok(await _svc.GetAllProductosAsync());

        [HttpPost]
        public async Task<ActionResult<ProductoDto>> Post(ProductCreateDto dto)
        {
            var created = await _svc.AddAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

    }
}
