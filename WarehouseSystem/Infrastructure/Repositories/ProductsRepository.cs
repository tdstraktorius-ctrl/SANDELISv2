using CsvHelper;
using Domain.Models;
using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly string _filePath;
    private readonly IMemoryCache _cache;
    private const string ProductsCacheKey = "ProductsListCacheKey";
    private static readonly object _fileLock = new object();

    public ProductsRepository(IConfiguration configuration, IMemoryCache cache)
    {
        _filePath = configuration.GetValue<string>("CsvFilePaths:Products")
            ?? throw new ArgumentNullException(nameof(configuration), "Products CSV file path is not configured.");
        _cache = cache;
    }

    public Product Get(long id)
    {
        // Get from cached list if possible for faster lookups
        var products = List();
        return products.FirstOrDefault(product => product.Id == id);
    }

    public List<Product> List()
    {
        // Try to get the list from cache
        if (_cache.TryGetValue(ProductsCacheKey, out List<Product> products))
        {
            return products;
        }

        // If not in cache, read from file, then cache it
        lock (_fileLock)
        {
            // Double-check lock pattern
            if (_cache.TryGetValue(ProductsCacheKey, out products))
            {
                return products;
            }

            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            products = csv.GetRecords<Product>().ToList();

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Example policy
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _cache.Set(ProductsCacheKey, products, cacheEntryOptions);
        }

        return products;
    }

    public Product Create(Product product)
    {
        lock (_fileLock)
        {
            // This logic assumes new products are appended. We need to read and rewrite the whole file
            // if we want the newly created product to have a proper ID from the system, but for now,
            // we will just append and invalidate the cache.
            var products = List();
            var newId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
            product.Id = (int)newId;

            products.Add(product);

            using var writer = new StreamWriter(_filePath, append: false);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(products);
        }

        _cache.Remove(ProductsCacheKey);
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var products = List();
                var productToUpdate = products.FirstOrDefault(p => p.Id == product.Id);
                if (productToUpdate != null)
                {
                    // Update all properties from the incoming product
                    productToUpdate.Name = product.Name;
                    productToUpdate.Description = product.Description;
                    productToUpdate.Barcode = product.Barcode;
                    productToUpdate.Quantity = product.Quantity;

                    using var writer = new StreamWriter(_filePath, append: false);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteRecords(products);
                }
            }
        });
        _cache.Remove(ProductsCacheKey);
    }

    public async Task DeleteAsync(int id)
    {
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var products = List();
                var productToDelete = products.FirstOrDefault(p => p.Id == id);
                if (productToDelete != null)
                {
                    products.Remove(productToDelete);
                    using var writer = new StreamWriter(_filePath, append: false);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteRecords(products);
                }
            }
        });
        _cache.Remove(ProductsCacheKey);
    }
}
