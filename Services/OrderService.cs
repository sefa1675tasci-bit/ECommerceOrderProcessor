using ECommerceOrderProcessor.Models;
using System.Collections.Concurrent;
namespace ECommerceOrderProcessor.Services
{
    public class OrderService : IOrderService
    {
        // In-memory veri deposu (gerçek DB yerine)
        private static readonly ConcurrentDictionary<int, Order> _orders = new();
        private static int _nextId = 1;
        private readonly ILogger<OrderService> _logger;
        private readonly IProductService _productService;
        public OrderService(ILogger<OrderService> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }
        // ÖRNEK 1: Basit Task oluşturma ve durumları
        public async Task<Order> CreateOrderAsync(Order order)
        {
            _logger.LogInformation(" Sipariş oluşturma başladı: {OrderId}", order.Id);
            // Task durumları: Created (henüz başlamadı)
            var task = new Task<Order>(() =>
            {
                // Task durumu: WaitingToRun (çalışmayı bekliyor)
                _logger.LogInformation(" Sipariş işleniyor... Customer: {Customer}", order.CustomerName);
                // Simüle edilmiş işlem
                Thread.Sleep(1000);
                order.Id = _nextId++;
                order.OrderDate = DateTime.Now;
                order.Status = OrderStatus.Pending;
                // Her bir ürün için stok kontrolü
                foreach (var item in order.Items)
                {
                    var product = _productService.GetProductByIdAsync(item.ProductId).Result;
                    if (product != null && !product.HasStock(item.Quantity))
                    {
                        throw new InvalidOperationException($"Yetersiz stok: {product.Name}");
                    }
                }
                _orders.TryAdd(order.Id, order);
                _logger.LogInformation(" Sipariş başarıyla oluşturuldu: {OrderId}", order.Id);
                return order;
            });
            // Task durumu: WaitingForActivation
            _logger.LogInformation("Task durumu (başlamadan önce): {Status}", task.Status);
            // Task'i başlat
            task.Start();
            // Task durumu: Running
            _logger.LogInformation("Task durumu (başladıktan sonra): {Status}", task.Status);
            // Task'in tamamlanmasını bekle
            var result = await task;
            // Task durumu: RanToCompletion
            _logger.LogInformation("Task durumu (tamamlandıktan sonra): {Status}", task.Status);
            return result;
        }
        // ÖRNEK 2: CancellationToken ile sipariş işleme
        public async Task<Order> ProcessOrderWithCancellationAsync(int orderId, CancellationToken cancellationToken)
        {
            _logger.LogInformation(" Sipariş işleme başladı: {OrderId}", orderId);
            // CancellationToken'ın iptal edilip edilmediğini kontrol et
            cancellationToken.ThrowIfCancellationRequested();
            // Uzun süren işlem simülasyonu
            for (int i = 1; i <= 5; i++)
            {
                // Her aşamada iptal kontrolü
                cancellationToken.ThrowIfCancellationRequested();
                _logger.LogInformation("Sipariş işleniyor... Aşama {Stage}/5", i);
                // Simüle edilmiş işlem
                await Task.Delay(1000, cancellationToken);
            }
            // Siparişi bul ve durumunu güncelle
            if (_orders.TryGetValue(orderId, out var order))
            {
                order.Status = OrderStatus.Processing;
                _logger.LogInformation(" Sipariş işlendi: {OrderId}", orderId);
                return order;
            }
            throw new KeyNotFoundException($"Sipariş bulunamadı: {orderId}");
        }
        // ÖRNEK 3: Birden fazla task ile çalışma (WhenAll, WhenAny)
        public async Task<OrderProcessingResult> ProcessMultipleOrdersAsync(List<int> orderIds)
        {
            _logger.LogInformation(" Toplu sipariş işleme başladı. {Count} sipariş", orderIds.Count);
            var startTime = DateTime.Now;
            var result = new OrderProcessingResult();
            // Tüm task'leri oluştur
            var tasks = orderIds.Select(async orderId =>
            {
                try
                {
                    _logger.LogInformation("Sipariş işleniyor: {OrderId}", orderId);
                    // Her sipariş için işlem simülasyonu
                    await Task.Delay(new Random().Next(500, 2000));
                    if (_orders.TryGetValue(orderId, out var order))
                    {
                        order.Status = OrderStatus.Processing;
                        return new ProcessedOrder
                        {
                            OrderId = orderId,
                            Success = true,
                            Order = order
                        };
                    }
                    return new ProcessedOrder
                    {
                        OrderId = orderId,
                        Success = false,
                        ErrorMessage = "Sipariş bulunamadı"
                    };
                }
                catch (Exception ex)
                {
                    return new ProcessedOrder
                    {
                        OrderId = orderId,
                        Success = false,
                        ErrorMessage = ex.Message
                    };
                }
            });
            // Tüm task'lerin tamamlanmasını bekle
            var processedOrders = await Task.WhenAll(tasks);
            // İlk tamamlanan task'i bulma örneği
            var firstCompletedTask = await Task.WhenAny(tasks);
            _logger.LogInformation("İlk tamamlanan görev: {Status}", firstCompletedTask.Status);
            result.ProcessedOrders = processedOrders.ToList();
            result.SuccessCount = result.ProcessedOrders.Count(x => x.Success);
            result.FailedCount = result.ProcessedOrders.Count(x => !x.Success);
            result.ProcessingTime = DateTime.Now - startTime;
            _logger.LogInformation(" Toplu işlem tamamlandı. Başarılı: {SuccessCount}, Başarısız: {FailedCount}, Süre: {ProcessingTime}",
            result.SuccessCount, result.FailedCount, result.ProcessingTime);
            return result;
        }
        // ÖRNEK 4: Task durumlarını izleme
        public async Task MonitorTaskStatusAsync()
        {
            _logger.LogInformation(" Task Durumu İzleme Başladı");
            // Farklı durumlarda task'ler oluştur
            var completedTask = Task.CompletedTask;
            var faultedTask = Task.FromException(new Exception("Test hatası"));
            var cancelledTask = Task.FromCanceled(new CancellationToken(true));
            // Running task
            var runningTask = Task.Run(async () =>
            {
                await Task.Delay(5000);
                return "Tamamlandı";
            });
            _logger.LogInformation("Completed Task Status: {Status}", completedTask.Status);
            _logger.LogInformation("Faulted Task Status: {Status}", faultedTask.Status);
            _logger.LogInformation("Cancelled Task Status: {Status}", cancelledTask.Status);
            _logger.LogInformation("Running Task Status: {Status}", runningTask.Status);
            // Task durum değişimlerini izle
            while (!runningTask.IsCompleted)
            {
                _logger.LogInformation("Running Task Status Anlık: {Status}", runningTask.Status);
                await Task.Delay(500);
            }
            _logger.LogInformation("Running Task Final Status: {Status}", runningTask.Status);
        }
        // Diğer metodlar...
        public Task<Order?> GetOrderByIdAsync(int id)
        {
            _orders.TryGetValue(id, out var order);
            return Task.FromResult(order);
        }
        public Task<List<Order>> GetAllOrdersAsync()
        {
            return Task.FromResult(_orders.Values.ToList());
        }
        public async Task<Order> UpdateOrderStatusAsync(int id, OrderStatus status)
        {
            if (_orders.TryGetValue(id, out var order))
            {
                order.Status = status;
                return await Task.FromResult(order);
            }
            throw new KeyNotFoundException($"Sipariş bulunamadı: {id}");
        }
    }
    // Helper sınıflar
    public class OrderProcessingResult
    {
        public List<ProcessedOrder> ProcessedOrders { get; set; } = new();
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public bool AllSuccessful => FailedCount == 0;
    }
    public class ProcessedOrder
    {
        public int OrderId { get; set; }
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public Order? Order { get; set; }
    }
}