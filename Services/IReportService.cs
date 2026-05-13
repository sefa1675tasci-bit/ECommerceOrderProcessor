using ECommerceOrderProcessor.Models;
namespace ECommerceOrderProcessor.Services
{
    public interface IReportService
    {
        // async/await örneği
        Task<SalesReport> GenerateSalesReportAsync(DateTime startDate, DateTime endDate);
        // Parallel LINQ (PLINQ) örneği
        Task<SalesReport> GenerateParallelReportAsync(DateTime startDate, DateTime endDate);
        // Performans karşılaştırması için
        Task ComparePerformanceAsync();
    }
}