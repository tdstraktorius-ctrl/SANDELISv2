using Domain.Models;

namespace Application.Services.Interfaces;

public interface IProductsService
{
    public Product Get(long id);
    public List<Product> List(string? search);
    public Product Create(Product product);
}