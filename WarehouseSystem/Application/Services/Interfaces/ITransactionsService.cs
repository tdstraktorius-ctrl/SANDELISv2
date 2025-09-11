using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface ITransactionsService
    {
        Task CreateTransactionAsync(int customerId, int siteId, string pin, Dictionary<int, int> items);
        Task<IEnumerable<Transaction>> GetTransactionsHistoryAsync();
    }
}
