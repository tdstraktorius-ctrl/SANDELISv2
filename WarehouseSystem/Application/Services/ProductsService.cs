using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class ProductsService : IProductsService
{
    private readonly IProductsRepository _productsRepository;

    public ProductsService(IProductsRepository productsRepository)
    {
        _productsRepository = productsRepository;
    }

    public async Task<Product?> GetAsync(long id)
    {
        return await _productsRepository.GetAsync(id);
    }

    public async Task<List<Product>> ListAsync(string? search)
    {
        var products = await _productsRepository.ListAsync();

        if (string.IsNullOrWhiteSpace(search))
        {
            return products;
        }

        var filteredProducts = products.Where(p =>
            p.Name.Contains(search, System.StringComparison.OrdinalIgnoreCase) ||
            p.Barcode.Contains(search, System.StringComparison.OrdinalIgnoreCase) ||
            p.Id.ToString().Contains(search, System.StringComparison.OrdinalIgnoreCase)).ToList();

        return filteredProducts;
    }

    public async Task<Product> CreateAsync(Product product)
    {
        return await _productsRepository.CreateAsync(product);
    }
}
