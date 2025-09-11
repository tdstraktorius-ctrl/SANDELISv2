using Application.DTOs;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface ITransactionsService
    {
        Task<Transaction> CreateTransactionAsync(int customerId, int siteId, string pin, IEnumerable<Guid> inventoryItemIds, string transactionType, string confirmationType, string? signatureData);
        Task<Transaction> CreateSelfCheckoutTransactionAsync(int customerId, int siteId, Guid inventoryItemId);
        Task<Transaction> CreateSelfCheckoutTransactionAsync(int customerId, int siteId, List<int> productIds);
        Task<IEnumerable<Transaction>> GetTransactionsHistoryAsync();
        Task<Transaction> GetTransactionByIdAsync(int id);
        Task<Transaction> CreateWarehouseTransactionAsync(int requestSiteId, string requestTransactionType, List<TransactionItemDto> requestItems);
    }
}
