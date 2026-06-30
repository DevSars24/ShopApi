using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(Guid id);
    Task<(Order? order, string? error)> CreateAsync(CreateOrderDto dto);
}
