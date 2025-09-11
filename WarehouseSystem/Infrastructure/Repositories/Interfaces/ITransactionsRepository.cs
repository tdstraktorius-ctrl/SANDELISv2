using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

public interface ITransactionsRepository
{
    Task<Transaction> AddAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<Transaction> GetByIdAsync(int id);
}
