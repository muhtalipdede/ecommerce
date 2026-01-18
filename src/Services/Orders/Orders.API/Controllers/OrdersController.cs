using Orders.Application.DTOs.Requests;
using Orders.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Orders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var result = await _orderService.CreateOrderAsync(request);
            return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(string id)
    {
        try
        {
            var result = await _orderService.GetOrderAsync(id);
            return Ok(result);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetCustomerOrders(string customerId)
    {
        try
        {
            var result = await _orderService.GetCustomerOrdersAsync(customerId);
            return Ok(result);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] UpdateOrderStatusRequest request)
    {
        try
        {
            var result = await _orderService.UpdateOrderStatusAsync(id, request);
            return Ok(result);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(string id, [FromBody] string reason)
    {
        try
        {
            await _orderService.CancelOrderAsync(id, reason);
            return Ok(new { message = "Order cancelled successfully" });
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetOrdersByStatus(string status)
    {
        try
        {
            var result = await _orderService.GetOrdersByStatusAsync(status);
            return Ok(result);
        }
        catch
        {
            return StatusCode(500);
        }
    }
}