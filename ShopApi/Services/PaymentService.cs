using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ShopApi.Models;
using ShopApi.DTOs;
using ShopApi.Constants;

namespace ShopApi.Services;

public class PaymentService : IPaymentService
{
    private readonly IOrderService _orderService;
    public static readonly List<Payment> _payments = new();
    private static readonly object _lock = new();
    private static readonly Random _random = new();

    public PaymentService(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<Payment> ProcessAsync(ProcessPaymentDto dto)
    {
        // 1. Find the order by OrderId
        var order = await _orderService.GetByIdAsync(dto.OrderId);

        // 2. Return failed payment if order not found
        if (order == null)
        {
            var failedPayment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Status = PaymentStatus.Failed,
                FailureReason = AppConstants.OrderNotFound,
                ProcessedAt = DateTime.UtcNow
            };

            lock (_lock)
            {
                _payments.Add(failedPayment);
            }

            return failedPayment;
        }

        // 3. Simulate 40% failure
        bool isFailure;
        lock (_lock)
        {
            isFailure = _random.Next(100) < 40;
        }

        if (isFailure)
        {
            // 4. On failure: set FailureReason = AppConstants.PaymentGatewayTimeout
            var failedPayment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Status = PaymentStatus.Failed,
                FailureReason = AppConstants.PaymentGatewayTimeout,
                ProcessedAt = DateTime.UtcNow
            };

            // 5. On failure: set order Status = Failed
            order.Status = OrderStatus.Failed;

            lock (_lock)
            {
                _payments.Add(failedPayment);
            }

            return failedPayment;
        }
        else
        {
            // 6. On success: set order Status = Confirmed
            var successPayment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                Status = PaymentStatus.Success,
                FailureReason = null,
                ProcessedAt = DateTime.UtcNow
            };

            order.Status = OrderStatus.Confirmed;

            lock (_lock)
            {
                _payments.Add(successPayment);
            }

            return successPayment;
        }
    }
}
