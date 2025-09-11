namespace Domain.Models;

public class InventoryItem
{
    public Guid Id { get; set; }
    public int ProductId { get; set; }
    public DateTime DateOfReceipt { get; set; }
    public string QRCode { get; set; }
    public InventoryItemStatus Status { get; set; }
}

public enum InventoryItemStatus
{
    InStock,
    Taken
}
