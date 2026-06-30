using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.DTOs;
using ShopApi.Services;

using Microsoft.Extensions.Configuration;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IConfiguration _configuration;

    public PaymentsController(IPaymentService paymentService, IConfiguration configuration)
    {
        _paymentService = paymentService;
        _configuration = configuration;
    }

    [HttpPost("process")]
    [ProducesResponseType(typeof(Payment), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Process([FromBody] ProcessPaymentDto dto)
    {
        var isStaging = _configuration.GetValue<bool>("IsStaging");

        if (isStaging)
        {
            return StatusCode(500, new
            {
                environment = "Staging",
                error = "Payment Gateway configuration mismatch in Staging environment!",
                detail = "Gateway: Stripe-V3. Retries exhausted. Contact DevOps."
            });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var payment = await _paymentService.ProcessAsync(dto);

        if (payment.Status == PaymentStatus.Failed)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = payment.FailureReason,
                payment = payment
            });
        }

        return Ok(payment);
    }
}
