using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

public interface IInventoryItemRepository
{
    InventoryItem Get(Guid id);
    List<InventoryItem> List();
    List<InventoryItem> ListByProductId(int productId);
    InventoryItem Create(InventoryItem inventoryItem);
    Task UpdateAsync(InventoryItem inventoryItem);
    Task DeleteAsync(Guid id);
}
