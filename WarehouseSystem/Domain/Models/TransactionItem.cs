namespace Domain.Models;

public class TransactionItem
{
    public int TransactionId { get; set; }
    public Guid InventoryItemId { get; set; }
}
