using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Presentation.Controllers;

[ApiController]
[Route("transactions")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionsService _transactionsService;

    public TransactionsController(ITransactionsService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] IEnumerable<TransactionItemRequest> items)
    {
        if (items == null || !items.Any())
        {
            return BadRequest("Transaction must contain at least one item.");
        }

        try
        {
            await _transactionsService.CreateTransactionAsync(items);
            return Ok("Transaction created successfully.");
        }
        catch (Exception ex)
        {
            // For CIKLAS 6 (Insufficient Stock), this will catch the exception from the service
            // and return a client-friendly error message.
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _transactionsService.GetTransactionsHistoryAsync();
        return Ok(history);
    }
}
