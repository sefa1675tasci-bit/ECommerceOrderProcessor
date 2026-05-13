using ECommerceOrderProcessor.Models;
using ECommerceOrderProcessor.Services;
using Microsoft.AspNetCore.Mvc;
namespace ECommerceOrderProcessor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;
        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }
        // ÖRNEK: Parallel.For ile toplu stok güncelleme
        [HttpPost("bulk-stock-update")]
        public async Task<IActionResult> BulkStockUpdate([FromBody] Dictionary<int, int> stockUpdates)
        {
            if (stockUpdates == null || !stockUpdates.Any())
                return BadRequest(new { Error = "En az bir stok güncellemesi giriniz" });
            _logger.LogInformation("Toplu stok güncelleme isteği alındı: {Count} ürün", stockUpdates.Count);
            await _productService.BulkStockUpdateAsync(stockUpdates);
            return Ok(new
            {
                Message = "Toplu stok güncelleme tamamlandı",
                ProcessedCount = stockUpdates.Count
            });
        }
        // ÖRNEK: Parallel.ForEach ile toplu işlem
        [HttpPost("batch-process")]
        public async Task<IActionResult> ProcessProductBatch([FromBody] List<int> productIds)
        {
            if (productIds == null || !productIds.Any())
                return BadRequest(new { Error = "En az bir ürün ID'si giriniz" });
            _logger.LogInformation("Toplu ürün işleme isteği alındı: {Count} ürün", productIds.Count);
            await _productService.ProcessProductBatchAsync(productIds);
            return Ok(new
            {
                Message = "Toplu ürün işleme tamamlandı",
                ProcessedCount = productIds.Count
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            var result = await _productService.CreateProductAsync(product);
            return Ok(new { Message = "Ürün oluşturuldu", Product = result });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }
    }
}