using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

public interface IInventoryItemRepository
{
    Task<InventoryItem> GetAsync(Guid id);
    Task<List<InventoryItem>> ListAllAsync();
    Task<List<InventoryItem>> ListByProductIdAsync(int productId);
    Task<InventoryItem> GetAvailableItemByProductId(int productId);
    Task<InventoryItem> CreateAsync(InventoryItem inventoryItem);
    Task UpdateAsync(InventoryItem inventoryItem);
    Task DeleteAsync(Guid id);
}
