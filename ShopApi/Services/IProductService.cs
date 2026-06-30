using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> CreateAsync(CreateProductDto dto);
    Task<Product?> UpdateAsync(Guid id, UpdateProductDto dto);
    Task<bool> DeleteAsync(Guid id);
}
