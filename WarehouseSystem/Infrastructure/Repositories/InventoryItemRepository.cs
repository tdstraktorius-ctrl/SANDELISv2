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

    public async Task<InventoryItem> GetAsync(Guid id)
    {
        var items = await ListAllAsync();
        return items.FirstOrDefault(item => item.Id == id);
    }

    public async Task<List<InventoryItem>> ListAllAsync()
    {
        if (_cache.TryGetValue(InventoryItemsCacheKey, out List<InventoryItem> items))
        {
            return items;
        }

        return await Task.Run(() =>
        {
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
                return items;
            }
        });
    }

    public async Task<List<InventoryItem>> ListByProductIdAsync(int productId)
    {
        var items = await ListAllAsync();
        return items.Where(item => item.ProductId == productId).ToList();
    }

    public async Task<InventoryItem> GetAvailableItemByProductId(int productId)
    {
        return await Task.Run(() =>
        {
            var items = List();
            return items.FirstOrDefault(item => item.ProductId == productId && item.Status == InventoryItemStatus.InStock);
        });
    }

    public async Task<InventoryItem> CreateAsync(InventoryItem inventoryItem)
    {
        await Task.Run(async () =>
        {
            lock (_fileLock)
            {
                var items = await ListAllAsync();
                items.Add(inventoryItem);

                using var writer = new StreamWriter(_filePath, append: false);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(items);
            }
        });

        _cache.Remove(InventoryItemsCacheKey);
        return inventoryItem;
    }

    public async Task UpdateAsync(InventoryItem inventoryItem)
    {
        await Task.Run(async () =>
        {
            lock (_fileLock)
            {
                var items = await ListAllAsync();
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
        await Task.Run(async () =>
        {
            lock (_fileLock)
            {
                var items = await ListAllAsync();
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
