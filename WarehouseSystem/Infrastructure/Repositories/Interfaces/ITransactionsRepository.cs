using Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces;

public record TransactionData(Guid TransactionId, string TransactionType, DateTime Timestamp, int ProductId, int Quantity);

public interface ITransactionsRepository
{
    Task AddAsync(Transaction transaction);
    Task<IEnumerable<TransactionData>> GetAllAsync();
}
