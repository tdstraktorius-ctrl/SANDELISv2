using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces;

public interface IProductsRepository
{
    Task<Product?> GetAsync(long id);
    Task<List<Product>> ListAsync();
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
}