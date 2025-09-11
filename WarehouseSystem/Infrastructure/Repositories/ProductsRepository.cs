using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private const string _filePath = "C:\\Test\\products.csv";
    private readonly IMemoryCache _memoryCache;
    private const string _productsCacheKey = "ProductsList";

    public ProductsRepository(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public async Task<List<Product>> ListAsync()
    {
        return await _memoryCache.GetOrCreateAsync(_productsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5); // Cache for 5 minutes

            if (!File.Exists(_filePath))
            {
                return new List<Product>();
            }

            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var records = new List<Product>();
            await foreach (var record in csv.GetRecordsAsync<Product>())
            {
                records.Add(record);
            }
            return records;
        });
    }

    public async Task<Product?> GetAsync(long id)
    {
        var products = await ListAsync();
        return products.FirstOrDefault(p => p.Id == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        var products = await ListAsync();
        // Simple ID generation for the new product
        product.Id = (products.Any() ? products.Max(p => p.Id) : 0) + 1;

        products.Add(product);

        using (var writer = new StreamWriter(_filePath))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            await csv.WriteRecordsAsync(products);
        }

        _memoryCache.Remove(_productsCacheKey);
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        var products = await ListAsync();
        var productToUpdate = products.FirstOrDefault(p => p.Id == product.Id);

        if (productToUpdate != null)
        {
            // Update properties
            productToUpdate.Name = product.Name;
            productToUpdate.Barcode = product.Barcode;
            productToUpdate.Description = product.Description;
            productToUpdate.Quantity = product.Quantity;
        }
        else
        {
            // Or throw not found exception
            return;
        }

        using (var writer = new StreamWriter(_filePath))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            await csv.WriteRecordsAsync(products);
        }

        _memoryCache.Remove(_productsCacheKey);
    }
}
