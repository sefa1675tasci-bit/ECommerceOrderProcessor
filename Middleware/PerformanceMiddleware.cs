using System.Diagnostics;
namespace ECommerceOrderProcessor.Middleware
{
    public class PerformanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PerformanceMiddleware> _logger;
        public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            // Request ID oluştur (tracking için)
            var requestId = Guid.NewGuid().ToString();
            context.Response.Headers.Add("X-Request-ID", requestId);
            _logger.LogInformation(" Request başladı: {Method} {Path} [ID: {RequestId}]",
            context.Request.Method, context.Request.Path, requestId);
            try
            {
                await _next(context);
                stopwatch.Stop();
                var elapsedMs = stopwatch.ElapsedMilliseconds;
                _logger.LogInformation(" Request tamamlandı: {Method} {Path} - Status: {StatusCode} - Süre: {ElapsedMs} ms [ID: {RequestId}]",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs, requestId);
                // Yavaş istek uyarısı (3 saniyeden uzun sürenler)
                if (elapsedMs > 3000)
                {
                    _logger.LogWarning(" Yavaş request tespit edildi: {Method} {Path} - {ElapsedMs} ms [ID: {RequestId}]",
                    context.Request.Method, context.Request.Path, elapsedMs, requestId);
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, " Request hatası: {Method} {Path} - {ElapsedMs} ms [ID: {RequestId}]",
                context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds, requestId);
                throw;
            }
        }
    }
}