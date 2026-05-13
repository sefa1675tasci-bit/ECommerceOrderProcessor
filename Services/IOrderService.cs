using ECommerceOrderProcessor.Models;
namespace ECommerceOrderProcessor.Services
{
    public interface IOrderService
    {
        // Task ile farklı senaryolar
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order> UpdateOrderStatusAsync(int id, OrderStatus status);
        // İptal mekanizması ile çalışan metodlar
        Task<Order> ProcessOrderWithCancellationAsync(int orderId, CancellationToken cancellationToken);
        // Birden fazla task ile çalışma
        Task<OrderProcessingResult> ProcessMultipleOrdersAsync(List<int> orderIds);
        // Task durumlarını gösteren metod
        Task MonitorTaskStatusAsync();
    }
}