using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using ShopApi.Services;
using ShopApi.Models;
using DebugProbe.AspNetCore.Extensions;



var builder = WebApplication.CreateBuilder(args);

// 1. builder.Services.AddControllers()
builder.Services.AddControllers();

// 2. builder.Services.AddEndpointsApiExplorer()
builder.Services.AddEndpointsApiExplorer();

// 3. builder.Services.AddSwaggerGen with title "ShopApi - DebugProbe Demo"
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopApi - DebugProbe Demo", Version = "v1" });
});

// 4. Register IProductService -> ProductService (Singleton)
builder.Services.AddSingleton<IProductService, ProductService>();

// 5. Register IOrderService -> OrderService (Singleton)
builder.Services.AddSingleton<IOrderService, OrderService>();

// 6. Register IPaymentService -> PaymentService (Singleton)
builder.Services.AddSingleton<IPaymentService, PaymentService>();

// 7. builder.Services.AddDebugProbe(options => { ... })
builder.Services.AddDebugProbe(options =>
{
    options.MaxEntries = 50;
    options.MaxBodyCaptureSizeKb = 256;
    options.AllowLocalCompareTargets = true;
    options.CaptureOutgoingHttpClientRequests = true;
    options.AllowUiInProduction = true;
});

var app = builder.Build();

// Seed Data (add inside Program.cs after building app)
SeedData();

// 8. app.UseDebugProbe()  <- FIRST middleware
app.UseDebugProbe();

// 9. app.UseSwagger()
app.UseSwagger();

// 10. app.UseSwaggerUI()
app.UseSwaggerUI();

// 11. app.UseHttpsRedirection()
app.UseHttpsRedirection();

// 12. app.UseAuthorization()
app.UseAuthorization();

// 13. app.MapControllers()
app.MapControllers();

app.Run();

void SeedData()
{
    ProductService._products.AddRange(new List<Product>
    {
        new()
        {
            Name = "MacBook Pro 14",
            Description = "Apple M3 Pro chip, 18GB RAM, 512GB SSD",
            Price = 1999.99m,
            Stock = 15
        },
        new()
        {
            Name = "Samsung Galaxy S24",
            Description = "6.2 inch display, 256GB storage, 50MP camera",
            Price = 899.99m,
            Stock = 30
        },
        new()
        {
            Name = "Sony WH-1000XM5",
            Description = "Industry leading noise cancellation headphones",
            Price = 349.99m,
            Stock = 50
        },
        new()
        {
            Name = "iPad Air M2",
            Description = "11 inch Liquid Retina display, 256GB WiFi",
            Price = 749.99m,
            Stock = 20
        },
        new()
        {
            Name = "Logitech MX Master 3S",
            Description = "Advanced wireless mouse, 8K DPI sensor",
            Price = 99.99m,
            Stock = 100
        }
    });
}
