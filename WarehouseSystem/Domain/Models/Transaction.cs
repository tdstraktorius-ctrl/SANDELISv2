using System;

namespace Domain.Models;

using System.Collections.Generic;

public class Transaction
{
    public Guid Id { get; set; }
    public string TransactionType { get; set; } // "take" or "return"
    public DateTime Timestamp { get; set; }
    public List<TransactionItem> Items { get; set; } = new List<TransactionItem>();
}
