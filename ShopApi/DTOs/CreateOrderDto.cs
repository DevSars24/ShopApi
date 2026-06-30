using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class CreateOrderDto
{
    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public List<OrderItemDto> Items { get; set; } = new();
}
