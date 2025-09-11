using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

using Domain.Constants;

[ApiController]
[Route("products")]
[Authorize]
public class ProductsController(IProductsService productsService) : Controller
{
    private readonly IProductsService _productsService = productsService;

    [HttpGet("{id}")]
    [Authorize(Policy = Permissions.Products.View)]
    public async Task<IActionResult> Get(long id)
    {
        var product = await _productsService.Get(id);
        return Ok(product);
    }

    [HttpGet()]
    [Authorize(Policy = Permissions.Products.View)]
    public async Task<IActionResult> List([FromQuery] string? search)
    {
        var products = await _productsService.List(search);
        return Ok(products);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Products.Create)]
    public IActionResult Create(Product product)
    {
        var newProduct = _productsService.Create(product);
        return Ok(newProduct);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.Products.Edit)]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }
        await _productsService.UpdateAsync(product);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.Products.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _productsService.DeleteAsync(id);
        return NoContent();
    }
}
