using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class CreateProductDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [Range(0, 10000)]
    public int Stock { get; set; }
}
