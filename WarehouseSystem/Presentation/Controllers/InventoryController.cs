using Application.Services.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("inventory")]
[Authorize]
public class InventoryController : Controller
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("receive")]
    [Authorize(Policy = Permissions.Products.Create)] // Assuming receiving items requires create product permission
    public async Task<IActionResult> ReceiveItems(ReceiveItemsRequest request)
    {
        var receivedItems = new List<Domain.Models.InventoryItem>();
        for (int i = 0; i < request.Quantity; i++)
        {
            var newItem = await _inventoryService.ReceiveItem(request.ProductId, DateTime.UtcNow);
            receivedItems.Add(newItem);
        }

        return Ok(receivedItems);
    }

    [HttpGet]
    [Authorize(Policy = Permissions.Products.View)] // Assuming viewing inventory requires view product permission
    public async Task<IActionResult> GetAllItems()
    {
        var items = await _inventoryService.GetAllItemsAsync();
        return Ok(items);
    }
}

public class ReceiveItemsRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
