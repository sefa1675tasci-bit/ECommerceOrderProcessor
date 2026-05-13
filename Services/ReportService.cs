using ECommerceOrderProcessor.Models;
using System.Collections.Concurrent;
using System.Diagnostics;
namespace ECommerceOrderProcessor.Services
{
    public class ReportService : IReportService
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ILogger<ReportService> _logger;
        public ReportService(IOrderService orderService, IProductService productService, ILogger<ReportService> logger)
        {
            _orderService = orderService;
            _productService = productService;
            _logger = logger;
        }
        // ÖRNEK 7: Geleneksel async/await ile rapor oluşturma
        public async Task<SalesReport> GenerateSalesReportAsync(DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation(" Rapor oluşturma başladı (Async/Await)");
            var stopwatch = Stopwatch.StartNew();
            // Tüm siparişleri al
            var orders = await _orderService.GetAllOrdersAsync();
            // Filtreleme
            var filteredOrders = orders.Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate).ToList();
            var report = new SalesReport
            {
                ReportDate = DateTime.Now,
                TotalOrders = filteredOrders.Count,
                TotalRevenue = filteredOrders.Sum(o => o.TotalAmount),
                AverageOrderValue = filteredOrders.Any() ? (double)filteredOrders.Average(o => o.TotalAmount) : 0
            };
            // Kategori bazlı satışlar
            var categorySales = new Dictionary<string, int>();
            foreach (var order in filteredOrders)
            {
                foreach (var item in order.Items)
                {
                    var product = await _productService.GetProductByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        if (!categorySales.ContainsKey(product.Category))
                            categorySales[product.Category] = 0;
                        categorySales[product.Category] += item.Quantity;
                    }
                }
            }
            report.CategorySales = categorySales;
            stopwatch.Stop();
            _logger.LogInformation(" Rapor oluşturma tamamlandı (Async/Await). Süre: {ElapsedTime} ms", stopwatch.ElapsedMilliseconds);
            return report;
        }
        // ÖRNEK 8: PLINQ (Parallel LINQ) ile rapor oluşturma
        public async Task<SalesReport> GenerateParallelReportAsync(DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation(" Rapor oluşturma başladı (PLINQ - Paralel)");
            var stopwatch = Stopwatch.StartNew();
            var orders = await _orderService.GetAllOrdersAsync();
            // PLINQ ile paralel filtreleme
            var filteredOrders = orders
            .AsParallel() // Paralel sorgu yap
            .WithDegreeOfParallelism(Environment.ProcessorCount) // Maksimum paralellik
            .WithExecutionMode(ParallelExecutionMode.ForceParallelism) // Her zaman paralel çalış
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
            .ToList();
            // PLINQ ile paralel hesaplamalar
            var totalRevenue = filteredOrders
            .AsParallel()
            .Sum(o => o.TotalAmount);
            var averageOrderValue = filteredOrders.Any() ?
            filteredOrders.AsParallel().Average(o => (double)o.TotalAmount) : 0;
            // Paralel grup işlemleri
            var categorySales = filteredOrders
            .SelectMany(o => o.Items)
            .AsParallel()
            .GroupBy(i => GetProductCategory(i.ProductId).Result)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
            // En çok satan ürünler (paralel)
            var topProducts = filteredOrders
            .SelectMany(o => o.Items)
            .AsParallel()
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalQuantity = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.TotalPrice)
            })
            .OrderByDescending(x => x.TotalQuantity)
            .Take(10)
            .Select(async x => new TopSellingProduct
            {
                ProductName = (await _productService.GetProductByIdAsync(x.ProductId))?.Name ?? "Bilinmiyor",
                TotalQuantitySold = x.TotalQuantity,
                Revenue = x.Revenue
            })
            .ToList();
            var topProductsList = new List<TopSellingProduct>();
            foreach (var productTask in topProducts)
            {
                topProductsList.Add(await productTask);
            }
            var report = new SalesReport
            {
                ReportDate = DateTime.Now,
                TotalOrders = filteredOrders.Count,
                TotalRevenue = totalRevenue,
                AverageOrderValue = averageOrderValue,
                CategorySales = categorySales,
                TopSellingProducts = topProductsList
            };
            stopwatch.Stop();
            _logger.LogInformation(" Rapor oluşturma tamamlandı (PLINQ). Süre: {ElapsedTime} ms", stopwatch.ElapsedMilliseconds);
            return report;
        }
        private async Task<string> GetProductCategory(int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            return product?.Category ?? "Diğer";
        }
        // ÖRNEK 9: Performans karşılaştırması
        public async Task ComparePerformanceAsync()
        {
            _logger.LogInformation(" Performans Karşılaştırması Başlıyor");
            // Senkron vs Async vs Paralel performans testi
            var iterationCount = 100;
            var numbers = Enumerable.Range(1, 1000).ToList();
            // 1. SENKRON işlem
            var sw1 = Stopwatch.StartNew();
            var syncResults = new List<int>();
            foreach (var num in numbers)
            {
                syncResults.Add(HeavyComputation(num));
                await Task.Delay(1); // Simülasyon
            }
            sw1.Stop();
            // 2. ASYNC/AWAIT işlem
            var sw2 = Stopwatch.StartNew();
            var asyncTasks = numbers.Select(async num => await Task.Run(() => HeavyComputation(num)));
            var asyncResults = await Task.WhenAll(asyncTasks);
            sw2.Stop();
            // 3. PARALEL işlem
            var sw3 = Stopwatch.StartNew();
            var parallelResults = new ConcurrentBag<int>();
            Parallel.ForEach(numbers, num =>
            {
                parallelResults.Add(HeavyComputation(num));
            });
            sw3.Stop();
            // 4. PLINQ işlem
            var sw4 = Stopwatch.StartNew();
            var plinqResults = numbers.AsParallel().Select(num => HeavyComputation(num)).ToList();
            sw4.Stop();
            _logger.LogInformation(
            " Performans Karşılaştırması:\n" +
            "Senkron: {SyncTime} ms\n" +
            "Async/Await: {AsyncTime} ms\n" +
            "Parallel.ForEach: {ParallelTime} ms\n" +
            "PLINQ: {PlinqTime} ms",
            sw1.ElapsedMilliseconds,
            sw2.ElapsedMilliseconds,
            sw3.ElapsedMilliseconds,
            sw4.ElapsedMilliseconds);
            // En hızlı yöntemi belirle
            var fastest = new[]
            {
new { Method = "Senkron", Time = sw1.ElapsedMilliseconds },
new { Method = "Async/Await", Time = sw2.ElapsedMilliseconds },
new { Method = "Parallel.ForEach", Time = sw3.ElapsedMilliseconds },
new { Method = "PLINQ", Time = sw4.ElapsedMilliseconds }
}.OrderBy(x => x.Time).First();
            _logger.LogInformation(" En hızlı yöntem: {Method} ({Time} ms)", fastest.Method, fastest.Time);
        }
        private int HeavyComputation(int input)
        {
            // Ağır hesaplama simülasyonu
            double result = 0;
            for (int i = 0; i < 100000; i++)
            {
                result += Math.Sqrt(input * i);
            }
            return (int)result % 1000;
        }
    }
}