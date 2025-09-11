using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

using System.Threading.Tasks;

public interface IProductsRepository
{
    public Product Get(long id);
    public List<Product> List();
    public Product Create(Product product);
    Task UpdateStockAsync(long productId, int newQuantity);
}