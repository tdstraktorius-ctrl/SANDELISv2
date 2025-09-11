using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("products")]
[Authorize]
public class ProductsController(IProductsService productsService) : Controller
{
    private readonly IProductsService _productsService = productsService;

    [HttpGet("{id}")]
    public IActionResult Get(long id)
    {
        var product = _productsService.Get(id);
        return Ok(product);
    }

    [HttpGet()]
    public IActionResult List([FromQuery] string? search)
    {
        var products = _productsService.List(search);
        return Ok(products);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse Worker")]
    public IActionResult Create(Product product)
    {
        var newProduct = _productsService.Create(product);
        return Ok(newProduct);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Warehouse Worker")]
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
    [Authorize(Roles = "Admin,Warehouse Worker")]
    public async Task<IActionResult> Delete(int id)
    {
        await _productsService.DeleteAsync(id);
        return NoContent();
    }
}
