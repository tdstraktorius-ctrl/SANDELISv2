using Domain.Models;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces;

public interface IProductsRepository
{
    public Product Get(long id);
    public List<Product> List();
    public Product Create(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}