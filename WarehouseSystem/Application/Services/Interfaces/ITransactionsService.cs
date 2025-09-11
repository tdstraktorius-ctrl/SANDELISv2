using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces;

public record TransactionItemRequest(int ProductId, int Quantity);

public record TransactionHistoryRecord(Guid TransactionId, string TransactionType, DateTime Timestamp, int ProductId, int Quantity);

public interface ITransactionsService
{
    Task CreateTransactionAsync(IEnumerable<TransactionItemRequest> items);
    Task<IEnumerable<TransactionHistoryRecord>> GetTransactionsHistoryAsync();
}
