using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsService _transactionsService;

        public TransactionsController(ITransactionsService transactionsService)
        {
            _transactionsService = transactionsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory()
        {
            var history = await _transactionsService.GetTransactionsHistoryAsync();
            return Ok(history);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            // The actual implementation of the service method is deferred to the next plan step.
            // For now, we just call it.
            await _transactionsService.CreateTransactionAsync(request.CustomerId, request.SiteId, request.Pin, request.Items);
            return Ok(); // Or CreatedAtAction, etc. For now, Ok is fine.
        }
    }

    public class CreateTransactionRequest
    {
        public int CustomerId { get; set; }
        public int SiteId { get; set; }
        public string Pin { get; set; } = string.Empty;
        public Dictionary<int, int> Items { get; set; } = new();
    }
}
