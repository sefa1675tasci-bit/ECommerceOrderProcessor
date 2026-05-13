using ECommerceOrderProcessor.Models;
namespace ECommerceOrderProcessor.Services
{
    public interface IProductService
    {
        Task<Product> CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task UpdateStockAsync(int productId, int quantity);
        // Parallel.For örneği için
        Task BulkStockUpdateAsync(Dictionary<int, int> stockUpdates);
        // Parallel.ForEach örneği için
        Task ProcessProductBatchAsync(List<int> productIds);
    }
}