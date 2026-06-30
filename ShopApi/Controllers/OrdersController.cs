using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.DTOs;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Order>>> GetAll()
    {
        var orders = await _orderService.GetAllAsync();
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Order>> GetById(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Order>> Create([FromBody] CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (order, error) = await _orderService.CreateAsync(dto);
        if (error != null)
        {
            return BadRequest(new { error });
        }

        return CreatedAtAction(nameof(GetById), new { id = order!.Id }, order);
    }

    [HttpGet("performance-demo")]
    [ProducesResponseType(typeof(object), 200)]
    public IActionResult GetPerformanceDemo([FromQuery] bool simulateLag)
    {
        if (simulateLag)
        {
            System.Threading.Thread.Sleep(2500);
        }

        return Ok(new
        {
            status = "Success",
            environment = simulateLag ? "Staging" : "Production",
            message = simulateLag
                ? "Slow response simulated"
                : "Fast response"
        });
    }
}
