using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Presentation.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(long id)
    {
        var product = await _productsService.GetAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpGet()]
    public async Task<IActionResult> List([FromQuery] string? search)
    {
        var products = await _productsService.ListAsync(search);
        return Ok(products);
    }

    [HttpPost()]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        var newProduct = await _productsService.CreateAsync(product);
        return CreatedAtAction(nameof(Get), new { id = newProduct.Id }, newProduct);
    }
}
