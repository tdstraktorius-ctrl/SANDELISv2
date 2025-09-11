using Domain.Models;

namespace Application.Services.Interfaces;

using System.Threading.Tasks;

public interface IProductsService
{
    Task<Product> Get(long id);
    Task<List<Product>> List(string? search = null);
    Product Create(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}