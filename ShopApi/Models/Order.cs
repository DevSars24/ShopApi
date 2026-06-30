using System;
using System.Collections.Generic;

namespace ShopApi.Models;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Failed = 2
}

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string CustomerName { get; set; }
    public required string CustomerEmail { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
