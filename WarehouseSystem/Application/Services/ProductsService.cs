using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;

namespace Application.Services;

public class ProductsService(IProductsRepository productsRepository) : IProductsService
{
    private readonly IProductsRepository _productsRepository = productsRepository;

    public Product Get(long id) => _productsRepository.Get(id);

    public List<Product> List(string? search)
    {
        var products = _productsRepository.List();

        if (string.IsNullOrWhiteSpace(search))
        {
            return products;
        }

        var filteredProducts = products.Where(p =>
            p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            p.Barcode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            p.Id.ToString().Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

        return filteredProducts;
    }

    public Product Create(Product product) => _productsRepository.Create(product);
}
