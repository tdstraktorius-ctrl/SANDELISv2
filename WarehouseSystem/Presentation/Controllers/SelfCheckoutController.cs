using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

[ApiController]
[Route("self-checkout")]
[Authorize]
public class SelfCheckoutController : Controller
{
    private readonly IInventoryService _inventoryService;
    private readonly ITransactionsService _transactionsService;

    public SelfCheckoutController(IInventoryService inventoryService, ITransactionsService transactionsService)
    {
        _inventoryService = inventoryService;
        _transactionsService = transactionsService;
    }

    [HttpPost("scan")]
    public async Task<IActionResult> Scan(ScanRequest request)
    {
        var item = await _inventoryService.GetItemByQRCode(request.QRCode);
        if (item == null)
        {
            return NotFound("Item not found.");
        }

        if (item.Status == Domain.Models.InventoryItemStatus.Taken)
        {
            return BadRequest("Item has already been taken.");
        }

        var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (customerIdClaim == null || !int.TryParse(customerIdClaim.Value, out var customerId))
        {
            return Unauthorized("User is not authenticated or customer ID is missing.");
        }

        var transaction = await _transactionsService.CreateSelfCheckoutTransactionAsync(customerId, request.SiteId, item.Id);

        return Ok(transaction);
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        var customerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (customerIdClaim == null || !int.TryParse(customerIdClaim.Value, out var customerId))
        {
            return Unauthorized("User is not authenticated or customer ID is missing.");
        }

        var transaction = await _transactionsService.CreateSelfCheckoutTransactionAsync(customerId, request.SiteId, request.ItemIds);

        return Ok(transaction);
    }
}

public class ScanRequest
{
    public string QRCode { get; set; }
    public int SiteId { get; set; }
}

public class CheckoutRequest
{
    public List<int> ItemIds { get; set; }
    public int SiteId { get; set; }
}
