using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IPaymentService
{
    Task<Payment> ProcessAsync(ProcessPaymentDto dto);
}
