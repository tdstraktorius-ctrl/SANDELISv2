using Domain.Models;

namespace Application.Services.Interfaces;

public interface IInventoryService
{
    Task<InventoryItem> ReceiveItem(int productId, DateTime dateOfReceipt);
    Task<InventoryItem> GetItemByQRCode(string qrCode);
    Task<List<InventoryItem>> GetItemsByProduct(int productId);
    Task<int> GetProductQuantity(int productId);
    Task<List<InventoryItem>> GetAllItemsAsync();
}
