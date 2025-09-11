namespace Domain.Models;

public class Transaction
{
    public int Id { get; set; }
    public string TransactionType { get; set; } // "take" or "return"
    public DateTime Timestamp { get; set; }
    public int CustomerId { get; set; }
    public int SiteId { get; set; }
    public string? SignatureFilePath { get; set; }
}
