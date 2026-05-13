namespace ECommerceOrderProcessor.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        // Stok kontrolü için yardımcı metod
        public bool HasStock(int requestedQuantity)
        {
            return StockQuantity >= requestedQuantity;
        }
        // Stok düşme metodu
        public void DecreaseStock(int quantity)
        {
            if (HasStock(quantity))
                StockQuantity -= quantity;
            else
                throw new InvalidOperationException($"Yetersiz stok! Ürün: {Name}, Mevcut: {StockQuantity}, İstenen: {quantity}");
        }
    }
}