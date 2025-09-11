using Domain.Models;

namespace Application.Services.Interfaces;

using System.Threading.Tasks;

public interface IProductsService
{
    public Product Get(long id);
    public List<Product> List(string? search = null);
    public Product Create(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}