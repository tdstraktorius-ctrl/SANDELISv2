using System;

namespace Domain.Models;

public class TransactionItem
{
    public Guid TransactionId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
