using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces;

public record TransactionHistoryRecord(Guid TransactionId, string TransactionType, DateTime Timestamp, int ProductId, int Quantity);

public interface ITransactionsService
{
    Task CreateTransactionAsync(CreateTransactionRequest request);
    Task<IEnumerable<TransactionHistoryRecord>> GetTransactionsHistoryAsync();
}
