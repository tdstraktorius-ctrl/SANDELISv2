using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private const string _filePath = "C:\\Test\\products.csv";

    public Product Get(long id)
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var products = csv.GetRecords<Product>().ToList();

        return products.FirstOrDefault(product => product.Id == id);
    }

    public List<Product> List()
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var products = csv.GetRecords<Product>().ToList();

        return products;
    }

    public Product Create(Product product)
    {
        using var writer = new StreamWriter(_filePath, append: true);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        if (new FileInfo(_filePath).Length == 0)
        {
            csv.WriteHeader<Product>();
            csv.NextRecord();
        }

        csv.WriteRecord(product);
        csv.NextRecord();

        return product;
    }

    public async Task UpdateStockAsync(long productId, int newQuantity)
    {
        List<Product> products;
        using (var reader = new StreamReader(_filePath))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            products = csv.GetRecords<Product>().ToList();
        }

        var productToUpdate = products.FirstOrDefault(p => p.Id == productId);
        if (productToUpdate != null)
        {
            productToUpdate.Quantity = newQuantity;
        }
        else
        {
            return;
        }

        using (var writer = new StreamWriter(_filePath))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            await csv.WriteRecordsAsync(products);
        }
    }
}
