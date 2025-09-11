using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Infrastructure.Repositories;

public class InventoryItemRepository : IInventoryItemRepository
{
    private readonly string _filePath;
    private readonly IMemoryCache _cache;
    private const string InventoryItemsCacheKey = "InventoryItemsListCacheKey";
    private static readonly object _fileLock = new object();

    public InventoryItemRepository(IConfiguration configuration, IMemoryCache cache)
    {
        _filePath = configuration.GetValue<string>("CsvFilePaths:InventoryItems")
            ?? throw new ArgumentNullException(nameof(configuration), "InventoryItems CSV file path is not configured.");
        _cache = cache;
    }

    public InventoryItem Get(Guid id)
    {
        var items = List();
        return items.FirstOrDefault(item => item.Id == id);
    }

    public List<InventoryItem> List()
    {
        if (_cache.TryGetValue(InventoryItemsCacheKey, out List<InventoryItem> items))
        {
            return items;
        }

        lock (_fileLock)
        {
            if (_cache.TryGetValue(InventoryItemsCacheKey, out items))
            {
                return items;
            }

            if (!File.Exists(_filePath))
            {
                return new List<InventoryItem>();
            }

            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            items = csv.GetRecords<InventoryItem>().ToList();

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _cache.Set(InventoryItemsCacheKey, items, cacheEntryOptions);
        }

        return items;
    }

    public List<InventoryItem> ListByProductId(int productId)
    {
        var items = List();
        return items.Where(item => item.ProductId == productId).ToList();
    }

    public InventoryItem Create(InventoryItem inventoryItem)
    {
        lock (_fileLock)
        {
            var items = List();
            items.Add(inventoryItem);

            using var writer = new StreamWriter(_filePath, append: false);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(items);
        }

        _cache.Remove(InventoryItemsCacheKey);
        return inventoryItem;
    }

    public async Task UpdateAsync(InventoryItem inventoryItem)
    {
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var items = List();
                var itemToUpdate = items.FirstOrDefault(i => i.Id == inventoryItem.Id);
                if (itemToUpdate != null)
                {
                    itemToUpdate.ProductId = inventoryItem.ProductId;
                    itemToUpdate.DateOfReceipt = inventoryItem.DateOfReceipt;
                    itemToUpdate.QRCode = inventoryItem.QRCode;
                    itemToUpdate.Status = inventoryItem.Status;

                    using var writer = new StreamWriter(_filePath, append: false);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteRecords(items);
                }
            }
        });
        _cache.Remove(InventoryItemsCacheKey);
    }

    public async Task DeleteAsync(Guid id)
    {
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var items = List();
                var itemToDelete = items.FirstOrDefault(i => i.Id == id);
                if (itemToDelete != null)
                {
                    items.Remove(itemToDelete);
                    using var writer = new StreamWriter(_filePath, append: false);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteRecords(items);
                }
            }
        });
        _cache.Remove(InventoryItemsCacheKey);
    }
}
