using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;
using ShopApi.Constants;

namespace ShopApi.Services;

public class OrderService : IOrderService
{
    private readonly IProductService _productService;
    public static readonly List<Order> _orders = new();
    private static readonly object _lock = new();
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public OrderService(IProductService productService)
    {
        _productService = productService;
    }

    public Task<List<Order>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_orders.ToList());
        }
    }

    public Task<Order?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            return Task.FromResult(order);
        }
    }

    public async Task<(Order? order, string? error)> CreateAsync(CreateOrderDto dto)
    {
        // Use semaphore to make the validation and stock deduction atomic
        await _semaphore.WaitAsync();
        try
        {
            // Group the items to handle duplicate product IDs in the request
            var groupedItems = dto.Items.GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) })
                .ToList();

            var productsToUpdate = new List<(Product product, int newStock)>();

            // 1. Validate each product exists and stock is sufficient
            foreach (var item in groupedItems)
            {
                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    return (null, AppConstants.ProductNotFound);
                }

                if (product.Stock < item.Quantity)
                {
                    return (null, AppConstants.InsufficientStock);
                }

                productsToUpdate.Add((product, product.Stock - item.Quantity));
            }

            // 2. Compile OrderItems and calculate TotalAmount
            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var item in dto.Items)
            {
                var product = await _productService.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    return (null, AppConstants.ProductNotFound);
                }

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                totalAmount += product.Price * item.Quantity;
            }

            // 3. Deduct stock from each product
            foreach (var update in productsToUpdate)
            {
                await _productService.UpdateAsync(update.product.Id, new UpdateProductDto
                {
                    Name = update.product.Name,
                    Description = update.product.Description,
                    Price = update.product.Price,
                    Stock = update.newStock
                });
            }

            // 4. Create and save order
            var order = new Order
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                Items = orderItems,
                TotalAmount = totalAmount,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            lock (_lock)
            {
                _orders.Add(order);
            }

            return (order, null);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
