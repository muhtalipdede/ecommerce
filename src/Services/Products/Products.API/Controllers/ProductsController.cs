using Microsoft.AspNetCore.Mvc;
using Products.Application.Services.Interfaces;

namespace Products.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedProducts([FromQuery] int limit)
    {
        try
        {
            var products = await _productService.GetFeaturedProductsAsync(limit);
            return Ok(products);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("discounted")]
    public async Task<IActionResult> GetDiscountedProducts([FromQuery] int limit)
    {
        try
        {
            var products = await _productService.GetDiscountedProductsAsync(limit);
            return Ok(products);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("new")]
    public async Task<IActionResult> GetNewProducts([FromQuery] int limit)
    {
        try
        {
            var products = await _productService.GetNewProductsAsync(limit);
            return Ok(products);
        }
        catch
        {
            return StatusCode(500);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        try
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        catch
        {
            return StatusCode(500);
        }
    }
}