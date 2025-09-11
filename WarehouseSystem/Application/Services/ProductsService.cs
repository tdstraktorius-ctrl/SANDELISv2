using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;

namespace Application.Services;

public class ProductsService(IProductsRepository productsRepository) : IProductsService
{
    private readonly IProductsRepository _productsRepository = productsRepository;

    public Product Get(long id) => _productsRepository.Get(id);

    public List<Product> List(string? search = null)
    {
        var products = _productsRepository.List();

        if (string.IsNullOrWhiteSpace(search))
        {
            return products;
        }

        var lowerCaseSearch = search.ToLowerInvariant();

        return products.Where(p =>
            p.Name.ToLowerInvariant().Contains(lowerCaseSearch) ||
            p.Barcode.ToLowerInvariant().Contains(lowerCaseSearch) ||
            p.Description.ToLowerInvariant().Contains(lowerCaseSearch)
        ).ToList();
    }

    public Product Create(Product product) => _productsRepository.Create(product);

    public async Task UpdateAsync(Product product)
    {
        await _productsRepository.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        await _productsRepository.DeleteAsync(id);
    }
}
