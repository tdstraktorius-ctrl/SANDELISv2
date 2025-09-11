using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

public interface IInventoryItemRepository
{
    Task<InventoryItem> GetAsync(Guid id);
    Task<InventoryItem> Get(Guid id);
    InventoryItem Get(Guid id);
    Task<List<InventoryItem>> ListAllAsync();
    Task<List<InventoryItem>> ListByProductIdAsync(int productId);
    Task<InventoryItem> GetAvailableItemByProductId(int productId);
    Task<IEnumerable<InventoryItem>> GetAvailableItemsByProductId(int productId, int quantity);
    Task<IEnumerable<InventoryItem>> GetTakenItemsByProductId(int productId, int quantity);
    Task AddAsync(InventoryItem inventoryItem);
    Task UpdateAsync(InventoryItem inventoryItem);
    Task DeleteAsync(Guid id);
}
