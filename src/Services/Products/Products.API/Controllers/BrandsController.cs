using Microsoft.AspNetCore.Mvc;
using Products.Application.Services.Interfaces;

namespace Products.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }
}