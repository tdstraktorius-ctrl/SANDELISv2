using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
using Domain.Constants;

    [ApiController]
    [Route("transactions")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _transactionsService;

        public TransactionsController(ITransactionsService transactionsService)
        {
            _transactionsService = transactionsService;
        }

        [HttpGet]
    [Authorize(Policy = Permissions.Transactions.ViewAll)]
        public async Task<IActionResult> GetHistory()
        {
            var history = await _transactionsService.GetTransactionsHistoryAsync();
            return Ok(history);
        }

        [HttpGet("{id}", Name = "GetTransactionById")]
    [Authorize(Policy = Permissions.Transactions.ViewAll)]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _transactionsService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return Ok(transaction);
        }

        [HttpPost]
    [Authorize(Policy = Permissions.Transactions.Create)]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            var newTransaction = await _transactionsService.CreateTransactionAsync(
                request.CustomerId,
                request.SiteId,
                request.Pin,
                request.InventoryItemIds,
                request.TransactionType,
                request.ConfirmationType,
                request.SignatureData);

            return CreatedAtAction(nameof(GetById), new { id = newTransaction.Id }, newTransaction);
        }

        [HttpPost("warehouse")]
        [Authorize(Policy = Permissions.Transactions.Create)]
        public async Task<IActionResult> WarehouseTransaction([FromBody] WarehouseTransactionRequest request)
        {
            var transaction = await _transactionsService.CreateWarehouseTransactionAsync(request.SiteId, request.TransactionType, request.Items);
            return Ok(transaction);
        }
    }

    public class CreateTransactionRequest
    {
        public int CustomerId { get; set; }
        public int SiteId { get; set; }
        public string Pin { get; set; } = string.Empty;
        public IEnumerable<Guid> InventoryItemIds { get; set; } = new List<Guid>();
        public string TransactionType { get; set; } = "take"; // Default to "take"
        public string ConfirmationType { get; set; } = "pin"; // 'pin' or 'signature'
        public string? SignatureData { get; set; } // base64 encoded image
    }

    public class WarehouseTransactionRequest
    {
        public string TransactionType { get; set; } = "receive"; // receive, pick, return
        public List<Application.DTOs.TransactionItemDto> Items { get; set; } = new();
        public int SiteId { get; set; }
    }
}
