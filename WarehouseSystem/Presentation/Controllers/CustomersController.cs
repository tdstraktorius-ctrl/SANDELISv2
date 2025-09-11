using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

using Domain.Constants;

[ApiController]
[Route("customers")]
[Authorize]
public class CustomersController(ICustomersService customersService) : Controller
{
    private readonly ICustomersService _customersService = customersService;

    [HttpGet("{id}")]
    [Authorize(Policy = Permissions.Customers.View)]
    public IActionResult Get(long id)
    {
        var customer = _customersService.Get(id);
        return Ok(customer);
    }

    [HttpGet()]
    [Authorize(Policy = Permissions.Customers.View)]
    public IActionResult List()
    {
        var customers = _customersService.List();
        return Ok(customers);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Customers.Create)]
    public IActionResult Create(Customer customer)
    {
        var newCustomer = _customersService.Create(customer);
        return Ok(newCustomer);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.Customers.Edit)]
    public async Task<IActionResult> Update(int id, Customer customer)
    {
        if (id != customer.Id)
        {
            return BadRequest();
        }
        await _customersService.UpdateAsync(customer);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.Customers.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _customersService.DeleteAsync(id);
        return NoContent();
    }
}
