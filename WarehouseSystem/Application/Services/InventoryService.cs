using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using QRCoder;

namespace Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryItemRepository _inventoryItemRepository;

    public InventoryService(IInventoryItemRepository inventoryItemRepository)
    {
        _inventoryItemRepository = inventoryItemRepository;
    }

    public async Task<InventoryItem> ReceiveItem(int productId, DateTime dateOfReceipt)
    {
        var newItem = new InventoryItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            DateOfReceipt = dateOfReceipt,
            Status = InventoryItemStatus.InStock
        };

        newItem.QRCode = newItem.Id.ToString();

        _inventoryItemRepository.Create(newItem);
        return newItem;
    }

    public async Task<InventoryItem> GetItemByQRCode(string qrCode)
    {
        var items = _inventoryItemRepository.List();
        return items.FirstOrDefault(i => i.QRCode == qrCode);
    }

    public async Task<List<InventoryItem>> GetItemsByProduct(int productId)
    {
        return _inventoryItemRepository.ListByProductId(productId);
    }

    public async Task<int> GetProductQuantity(int productId)
    {
        var items = _inventoryItemRepository.ListByProductId(productId);
        return items.Count(i => i.Status == InventoryItemStatus.InStock);
    }
}
