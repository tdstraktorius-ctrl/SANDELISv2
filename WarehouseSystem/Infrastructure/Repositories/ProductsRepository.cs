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
    private static readonly object _fileLock = new object();

    public Product Get(long id)
    {
        lock (_fileLock)
        {
            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var products = csv.GetRecords<Product>().ToList();
            return products.FirstOrDefault(product => product.Id == id);
        }
    }

    public List<Product> List()
    {
        lock (_fileLock)
        {
            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            return csv.GetRecords<Product>().ToList();
        }
    }

    public Product Create(Product product)
    {
        lock (_fileLock)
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
        }
        return product;
    }

    public async Task UpdateStockAsync(int productId, int newQuantity)
    {
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var products = List(); // Reuse the List method to get all products
                var productToUpdate = products.FirstOrDefault(p => p.Id == productId);

                if (productToUpdate != null)
                {
                    productToUpdate.Quantity = newQuantity;

                    // Overwrite the file with the updated list
                    using var writer = new StreamWriter(_filePath, append: false);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteRecords(products);
                }
            }
        });
    }
}
