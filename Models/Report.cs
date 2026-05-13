namespace ECommerceOrderProcessor.Models
{
    public class SalesReport
    {
        public DateTime ReportDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public Dictionary<string, int> CategorySales { get; set; } = new();
        public List<TopSellingProduct> TopSellingProducts { get; set; } = new();
        public double AverageOrderValue { get; set; }
    }
    public class TopSellingProduct
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }
}