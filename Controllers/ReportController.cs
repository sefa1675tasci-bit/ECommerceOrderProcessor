using ECommerceOrderProcessor.Services;
using Microsoft.AspNetCore.Mvc;
namespace ECommerceOrderProcessor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly ILogger<ReportController> _logger;
        public ReportController(IReportService reportService, ILogger<ReportController> logger)
        {
            _reportService = reportService;
            _logger = logger;
        }
        // ÖRNEK: Geleneksel async/await rapor
        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate > endDate)
                return BadRequest(new { Error = "Başlangıç tarihi bitiş tarihinden büyük olamaz" });
            _logger.LogInformation("Satış raporu isteği: {StartDate} - {EndDate}", startDate, endDate);
            var report = await _reportService.GenerateSalesReportAsync(startDate, endDate);
            return Ok(new
            {
                Message = "Rapor başarıyla oluşturuldu",
                Report = report,
                GeneratedAt = DateTime.Now
            });
        }
        // ÖRNEK: PLINQ ile paralel rapor
        [HttpGet("sales-parallel")]
        public async Task<IActionResult> GetParallelSalesReport([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate > endDate)
                return BadRequest(new { Error = "Başlangıç tarihi bitiş tarihinden büyük olamaz" });
            _logger.LogInformation("Paralel satış raporu isteği: {StartDate} - {EndDate}", startDate, endDate);
            var report = await _reportService.GenerateParallelReportAsync(startDate, endDate);
            return Ok(new
            {
                Message = "Paralel rapor başarıyla oluşturuldu",
                Report = report,
                GeneratedAt = DateTime.Now
            });
        }
        // ÖRNEK: Performans karşılaştırması
        [HttpGet("performance-test")]
        public async Task<IActionResult> PerformanceTest()
        {
            _logger.LogInformation("Performans testi başlatılıyor...");
            await _reportService.ComparePerformanceAsync();
            return Ok(new
            {
                Message = "Performans testi tamamlandı. Detaylar loglara yazıldı.",
                Timestamp = DateTime.Now
            });
        }
    }
}