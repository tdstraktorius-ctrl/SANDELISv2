using CsvHelper.Configuration.Attributes;

namespace Domain.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Barcode { get; set; }
    public string LegacyCode { get; set; }
    public string Description { get; set; }
    [Ignore]
    public int Quantity { get; set; }
}
