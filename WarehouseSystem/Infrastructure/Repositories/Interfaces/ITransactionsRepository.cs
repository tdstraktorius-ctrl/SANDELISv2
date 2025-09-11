using Domain.Models;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces;

public interface ITransactionsRepository
{
    Task AddAsync(Transaction transaction);
}
