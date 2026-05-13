using ECommerceOrderProcessor.Middleware;
using ECommerceOrderProcessor.Models;
using ECommerceOrderProcessor.Services;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Servis kayýtlarý
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IReportService, ReportService>();
// Logging yapýlandýrmasý
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
// CORS ayarlarý (Opsiyonel)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
// Custom middleware'leri ekle
app.UseMiddleware<PerformanceMiddleware>();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
// Seed data oluþturmak için sample sipariþler ekleyelim
using (var scope = app.Services.CreateScope())
{
    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
    // Test sipariþleri oluþtur
    var products = await productService.GetAllProductsAsync();
    if (products.Any())
    {
        var sampleOrders = new[]
        {
new Order
{
CustomerName = "Ahmet Yýlmaz",
CustomerEmail = "ahmet@example.com",
TotalAmount = 15500,
Items = new List<OrderItem>
{
new OrderItem { ProductId = 1, ProductName = "Laptop", Quantity = 1, UnitPrice = 15000 },
new OrderItem { ProductId = 2, ProductName = "Mouse", Quantity = 1, UnitPrice = 500 }
}
},
new Order
{
CustomerName = "Mehmet Demir",
CustomerEmail = "mehmet@example.com",
TotalAmount = 6000,
Items = new List<OrderItem>
{
new OrderItem { ProductId = 4, ProductName = "Monitör", Quantity = 1, UnitPrice = 5000 },
new OrderItem { ProductId = 3, ProductName = "Klavye", Quantity = 1, UnitPrice = 1000 }
}
}
};
        foreach (var order in sampleOrders)
        {
            await orderService.CreateOrderAsync(order);
        }
    }
}
app.Run();