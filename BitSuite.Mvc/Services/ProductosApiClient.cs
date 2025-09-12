
using BitSuite.Mvc.DTO;

namespace BitSuite.Mvc.Services
{
    public class ProductosApiClient
    {
        private readonly HttpClient _httpClient;
        public ProductosApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public Task<List<ProductoDto>?> GetAllProductosAsync()        
            => _httpClient.GetFromJsonAsync<List<ProductoDto>>("api/productos");

            /*var response = await _httpClient.GetAsync("api/productos");
            response.EnsureSuccessStatusCode();
            var productos = await response.Content.ReadFromJsonAsync<List<BitSuite.core.Entities.Producto>>();
            return productos ?? new List<BitSuite.core.Entities.Producto>();*/
        public async Task<ProductoDto?> CreateProductoAsync(ProductCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/productos", dto);
            if (response.IsSuccessStatusCode)
            {
                var createdProducto = await response.Content.ReadFromJsonAsync<ProductoDto>();
                return createdProducto;
            }
            else
            {
                // Manejar el error según sea necesario
                return null;
            }
        }

    }
}
