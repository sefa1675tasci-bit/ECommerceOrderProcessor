using System.ComponentModel.DataAnnotations;
namespace ECommerceOrderProcessor.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
    public enum OrderStatus
    {
        Pending, // Beklemede
        Processing, // İşleniyor
        Shipped, // Kargolandı
        Delivered, // Teslim edildi
        Cancelled // İptal edildi
    }
}