using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;

namespace Application.Services;

public class ProductsService : IProductsService
{
    private readonly IProductsRepository _productsRepository;
    private readonly IInventoryService _inventoryService;
    private readonly IInventoryItemRepository _inventoryItemRepository;

    public ProductsService(IProductsRepository productsRepository, IInventoryService inventoryService, IInventoryItemRepository inventoryItemRepository)
    {
        _productsRepository = productsRepository;
        _inventoryService = inventoryService;
        _inventoryItemRepository = inventoryItemRepository;
    }

    public async Task<Product> Get(long id)
    {
        var product = _productsRepository.Get(id);
        if (product != null)
        {
            product.Quantity = await _inventoryService.GetProductQuantity(product.Id);
        }
        return product;
    }

    public async Task<List<Product>> List(string? search = null)
    {
        var products = _productsRepository.List();

        foreach (var product in products)
        {
            product.Quantity = await _inventoryService.GetProductQuantity(product.Id);
        }

        if (string.IsNullOrWhiteSpace(search))
        {
            return products;
        }

        var lowerCaseSearch = search.ToLowerInvariant();

        return products.Where(p =>
            p.Name.ToLowerInvariant().Contains(lowerCaseSearch) ||
            p.Barcode.ToLowerInvariant().Contains(lowerCaseSearch) ||
            p.LegacyCode.ToLowerInvariant().Contains(lowerCaseSearch) ||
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
        var itemsToDelete = await _inventoryService.GetItemsByProduct(id);
        foreach (var item in itemsToDelete)
        {
            await _inventoryItemRepository.DeleteAsync(item.Id);
        }
        await _productsRepository.DeleteAsync(id);
    }
}
