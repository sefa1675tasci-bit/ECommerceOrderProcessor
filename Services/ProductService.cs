using ECommerceOrderProcessor.Models;
using System.Collections.Concurrent;
namespace ECommerceOrderProcessor.Services
{
    public class ProductService : IProductService
    {
        private static readonly ConcurrentDictionary<int, Product> _products = new();
        private static int _nextId = 1;
        private readonly ILogger<ProductService> _logger;
        public ProductService(ILogger<ProductService> logger)
        {
            _logger = logger;
            // Örnek ürünler ekle
            SeedProducts();
        }
        private void SeedProducts()
        {
            var products = new[]
            {
new Product { Id = _nextId++, Name = "Laptop", Price = 15000, StockQuantity = 10, Category = "Elektronik", IsActive = true },
new Product { Id = _nextId++, Name = "Mouse", Price = 500, StockQuantity = 50, Category = "Elektronik", IsActive = true },
new Product { Id = _nextId++, Name = "Klavye", Price = 1000, StockQuantity = 30, Category = "Elektronik", IsActive = true },
new Product { Id = _nextId++, Name = "Monitör", Price = 5000, StockQuantity = 15, Category = "Elektronik", IsActive = true },
new Product { Id = _nextId++, Name = "Kitap", Price = 100, StockQuantity = 100, Category = "Kitap", IsActive = true },
new Product { Id = _nextId++, Name = "Defter", Price = 50, StockQuantity = 200, Category = "Kırtasiye", IsActive = true },
new Product { Id = _nextId++, Name = "Kalem", Price = 25, StockQuantity = 500, Category = "Kırtasiye", IsActive = true },
};
            foreach (var product in products)
            {
                _products.TryAdd(product.Id, product);
            }
        }
        public Task<Product> CreateProductAsync(Product product)
        {
            product.Id = _nextId++;
            _products.TryAdd(product.Id, product);
            return Task.FromResult(product);
        }
        public Task<Product?> GetProductByIdAsync(int id)
        {
            _products.TryGetValue(id, out var product);
            return Task.FromResult(product);
        }
        public Task<List<Product>> GetAllProductsAsync()
        {
            return Task.FromResult(_products.Values.ToList());
        }
        public async Task UpdateStockAsync(int productId, int quantity)
        {
            if (_products.TryGetValue(productId, out var product))
            {
                product.DecreaseStock(quantity);
                _logger.LogInformation("Stok güncellendi: {ProductName}, Yeni Stok: {Stock}",
                product.Name, product.StockQuantity);
            }
            await Task.CompletedTask;
        }
        // ÖRNEK 5: Parallel.For ile toplu stok güncelleme
        public async Task BulkStockUpdateAsync(Dictionary<int, int> stockUpdates)
        {
            _logger.LogInformation(" Paralel stok güncelleme başladı. {Count} ürün güncellenecek", stockUpdates.Count);
            var startTime = DateTime.Now;
            var failedUpdates = new ConcurrentBag<(int ProductId, string Error)>();
            var successCount = 0;
            // ParallelOptions ile maksimum paralellik derecesini belirleyebiliriz
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount, // CPU çekirdek sayısı kadar paralel işlem
                                                                     // CancellationToken desteği
                CancellationToken = CancellationToken.None
            };
            // Parallel.For kullanımı
            var parallelResult = Parallel.ForEach(stockUpdates, parallelOptions, (update, state) =>
            {
                try
                {
                    var productId = update.Key;
                    var quantity = update.Value;
                    _logger.LogInformation("Ürün güncelleniyor (Thread {ThreadId}): ProductId={ProductId}, Quantity={Quantity}",
                    Thread.CurrentThread.ManagedThreadId, productId, quantity);
                    // Simüle edilmiş işlem
                    Thread.Sleep(100);
                    if (_products.TryGetValue(productId, out var product))
                    {
                        if (product.HasStock(quantity))
                        {
                            product.DecreaseStock(quantity);
                            Interlocked.Increment(ref successCount);
                            _logger.LogInformation(" Stok güncellendi: {ProductName}, Yeni Stok: {Stock}",
                            product.Name, product.StockQuantity);
                        }
                        else
                        {
                            throw new InvalidOperationException($"Yetersiz stok! Mevcut: {product.StockQuantity}, İstenen: {quantity}");
                        }
                    }
                    else
                    {
                        throw new KeyNotFoundException($"Ürün bulunamadı: {productId}");
                    }
                }
                catch (Exception ex)
                {
                    failedUpdates.Add((update.Key, ex.Message));
                    _logger.LogError(ex, "Ürün güncelleme hatası: ProductId={ProductId}", update.Key);
                    // İsteğe bağlı: Hata durumunda döngüyü durdur
                    // state.Break();
                }
            });
            var elapsedTime = DateTime.Now - startTime;
            _logger.LogInformation(
            " Paralel stok güncelleme tamamlandı. " +
            "Süre: {ElapsedTime} ms, " +
            "Başarılı: {SuccessCount}/{TotalCount}, " +
            "Başarısız: {FailedCount}",
            elapsedTime.TotalMilliseconds,
            successCount,
            stockUpdates.Count,
            failedUpdates.Count);
            if (failedUpdates.Any())
            {
                _logger.LogWarning("Başarısız güncellemeler: {FailedUpdates}",
                string.Join(", ", failedUpdates.Select(f => $"{f.ProductId}: {f.Error}")));
            }
            await Task.CompletedTask;
        }
        // ÖRNEK 6: Parallel.ForEach ile toplu işlem
        public async Task ProcessProductBatchAsync(List<int> productIds)
        {
            _logger.LogInformation(" Toplu ürün işleme başladı. {Count} ürün", productIds.Count);
            var results = new ConcurrentBag<ProductProcessingResult>();
            // Partitioning - büyük listeleri parçalara bölerek işleme
            var partitioner = Partitioner.Create(productIds, true); // Load balancing aktif
                                                                    // Parallel.ForEach ile partitioner kullanımı
            await Task.Run(() =>
            {
                Parallel.ForEach(partitioner, new ParallelOptions { MaxDegreeOfParallelism = 4 }, productId =>
                {
                    try
                    {
                        _logger.LogInformation("Ürün işleniyor: {ProductId} (Thread {ThreadId})",
                        productId, Thread.CurrentThread.ManagedThreadId);
                        // Simüle edilmiş işlemler
                        Thread.Sleep(200);
                        if (_products.TryGetValue(productId, out var product))
                        {
                            // Ürün işleme mantığı
                            var result = new ProductProcessingResult
                            {
                                ProductId = productId,
                                ProductName = product.Name,
                                ProcessedAt = DateTime.Now,
                                IsSuccess = true
                            };
                            results.Add(result);
                            _logger.LogInformation(" Ürün işlendi: {ProductName}", product.Name);
                        }
                        else
                        {
                            results.Add(new ProductProcessingResult
                            {
                                ProductId = productId,
                                IsSuccess = false,
                                ErrorMessage = "Ürün bulunamadı"
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new ProductProcessingResult
                        {
                            ProductId = productId,
                            IsSuccess = false,
                            ErrorMessage = ex.Message
                        });
                    }
                });
            });
            // Sonuçları özetle
            var successCount = results.Count(r => r.IsSuccess);
            _logger.LogInformation(" Toplu işlem tamamlandı. Başarılı: {SuccessCount}/{TotalCount}",
            successCount, productIds.Count);
            // Detaylı rapor
            foreach (var result in results.Where(r => !r.IsSuccess))
            {
                _logger.LogWarning("Başarısız ürün: ID={ProductId}, Hata={ErrorMessage}",
                result.ProductId, result.ErrorMessage);
            }
        }
    }
    public class ProductProcessingResult
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}