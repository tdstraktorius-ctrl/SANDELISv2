using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class TransactionsRepository : ITransactionsRepository
{
    private const string _filePath = "C:\\Test\\transactions.csv";

    public async Task AddAsync(Transaction transaction)
    {
        var records = new List<object>();
        foreach (var item in transaction.Items)
        {
            records.Add(new {
                TransactionId = transaction.Id,
                transaction.TransactionType,
                transaction.Timestamp,
                item.ProductId,
                item.Quantity
            });
        }

        var config = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = !File.Exists(_filePath) || new FileInfo(_filePath).Length == 0,
        };

        using var writer = new StreamWriter(_filePath, append: true);
        using var csv = new CsvWriter(writer, config);

        await csv.WriteRecordsAsync(records);
    }
}
