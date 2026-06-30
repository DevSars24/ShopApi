using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Services;

public class ProductService : IProductService
{
    public static readonly List<Product> _products = new();
    private static readonly object _lock = new();

    public Task<List<Product>> GetAllAsync()
    {
        lock (_lock)
        {
            // Return a copy to avoid concurrent modification issues during enumeration
            return Task.FromResult(_products.ToList());
        }
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }
    }

    public Task<Product> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        lock (_lock)
        {
            _products.Add(product);
        }

        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(Guid id, UpdateProductDto dto)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return Task.FromResult<Product?>(null);
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            return Task.FromResult<Product?>(product);
        }
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return Task.FromResult(false);
            }

            _products.Remove(product);
            return Task.FromResult(true);
        }
    }
}
