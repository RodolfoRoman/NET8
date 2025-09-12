using BitSuite.Mvc.DTO;
using BitSuite.Mvc.Services;
using Microsoft.AspNetCore.Mvc;


namespace BitSuite.Mvc.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ProductosApiClient _api;
        private readonly IPdfService _pdf;

        public ProductosController(ProductosApiClient api,IPdfService pdf)
        {
            _api = api;
            _pdf = pdf;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _api.GetAllProductosAsync() ?? new();
            return View(productos);

        }


        public IActionResult Create()
        {
            return View(new ProductCreateDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var created = await _api.CreateProductoAsync(dto);
            if (created != null)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error al crear el producto.");
                return View(dto);
            }


        }


        [HttpGet]
        public async Task<IActionResult> ExportPdf()
        {
            var productos = await _api.GetAllProductosAsync() ?? new();
            var pdfBytes = _pdf.BuildProductosPdf(productos);
            return File(pdfBytes, "application/pdf", $"productos_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }

    }
}
