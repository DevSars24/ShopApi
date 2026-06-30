using System;
using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class OrderItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}
