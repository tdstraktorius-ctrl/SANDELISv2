using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface ITransactionsService
    {
        Task<Transaction> CreateTransactionAsync(int customerId, int siteId, string pin, Dictionary<int, int> items, string transactionType, string confirmationType, string? signatureData);
        Task<IEnumerable<Transaction>> GetTransactionsHistoryAsync();
        Task<Transaction> GetTransactionByIdAsync(int id);
    }
}
