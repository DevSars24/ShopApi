using System;
using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class ProcessPaymentDto
{
    [Required]
    public Guid OrderId { get; set; }

    [Required]
    [Range(0.01, 9999999)]
    public decimal Amount { get; set; }
}
