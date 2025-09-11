using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces
{
    public interface ITransactionItemsRepository
    {
        Task AddRangeAsync(IEnumerable<TransactionItem> items);
    }
}
