using System.Collections.Generic;

namespace Application.DTOs;

public class CreateTransactionRequest
{
    public long CustomerId { get; set; }
    public string Pin { get; set; }
    public List<TransactionItemDto> Items { get; set; }
}

public class TransactionItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
