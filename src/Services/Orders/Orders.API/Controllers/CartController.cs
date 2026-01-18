using Microsoft.AspNetCore.Mvc;
using Orders.Application.DTOs.Requests;
using Orders.Application.Services.Interfaces;

namespace Orders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet()]
    public async Task<IActionResult> GetCart()
    {
        var cart = await _cartService.GetCartAsync();
        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItemToCart([FromBody] AddItemToCartRequest request)
    {
        var result = await _cartService.AddItemToCartAsync(request);
        return Ok(result);
    }
}