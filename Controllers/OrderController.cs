using ECommerceOrderProcessor.Models;
using ECommerceOrderProcessor.Services;
using Microsoft.AspNetCore.Mvc;
namespace ECommerceOrderProcessor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;
        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }
        // ÖRNEK: Basit Task oluşturma
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            try
            {
                var result = await _orderService.CreateOrderAsync(order);
                return Ok(new { Message = "Sipariş başarıyla oluşturuldu", Order = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sipariş oluşturma hatası");
                return BadRequest(new { Error = ex.Message });
            }
        }
        // ÖRNEK: CancellationToken ile iptal edilebilir işlem
        [HttpPost("{id}/process-with-cancellation")]
        public async Task<IActionResult> ProcessOrderWithCancellation(int id, CancellationToken cancellationToken)
        {
            try
            {
                // CancellationTokenSource ile timeout belirleme
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(30)); // 30 saniye timeout
                var result = await _orderService.ProcessOrderWithCancellationAsync(id, cts.Token);
                return Ok(new { Message = "Sipariş işlendi", Order = result });
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Sipariş işleme iptal edildi: {OrderId}", id);
                return StatusCode(408, new { Error = "İşlem zaman aşımına uğradı veya iptal edildi" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sipariş işleme hatası");
                return BadRequest(new { Error = ex.Message });
            }
        }
        // ÖRNEK: Birden fazla task ile çalışma
        [HttpPost("batch-process")]
        public async Task<IActionResult> ProcessMultipleOrders([FromBody] List<int> orderIds)
        {
            if (orderIds == null || !orderIds.Any())
                return BadRequest(new { Error = "En az bir sipariş ID'si giriniz" });
            var result = await _orderService.ProcessMultipleOrdersAsync(orderIds);
            return Ok(new
            {
                Message = "Toplu işlem tamamlandı",
                Result = result,
                Summary = new
                {
                    result.SuccessCount,
                    result.FailedCount,
                    result.ProcessingTime,
                    SuccessRate = result.SuccessCount / (double)(result.SuccessCount + result.FailedCount) * 100
                }
            });
        }
        // ÖRNEK: Task durumlarını izleme
        [HttpGet("monitor-tasks")]
        public async Task<IActionResult> MonitorTasks()
        {
            await _orderService.MonitorTaskStatusAsync();
            return Ok(new { Message = "Task durumları loglandı" });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound(new { Error = $"Sipariş bulunamadı: {id}" });
            return Ok(order);
        }
    }
}