using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories;

public class TransactionsRepository : ITransactionsRepository
{
    private readonly string _filePath;
    private static readonly object _fileLock = new object();

    public TransactionsRepository(IConfiguration configuration)
    {
        _filePath = configuration.GetValue<string>("CsvFilePaths:Transactions")
            ?? throw new ArgumentNullException(nameof(configuration), "Transactions CSV file path is not configured.");
    }

    public async Task<Transaction> AddAsync(Transaction transaction)
    {
        // CsvHelper doesn't have great async support for writing single records,
        // so we'll wrap the synchronous part in a Task.Run to avoid blocking.
        await Task.Run(() =>
        {
            lock (_fileLock)
            {
                var fileExists = File.Exists(_filePath);
                using var writer = new StreamWriter(_filePath, append: true);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

                if (!fileExists || new FileInfo(_filePath).Length == 0)
                {
                    csv.WriteHeader<Transaction>();
                    csv.NextRecord();
                }

                csv.WriteRecord(transaction);
                csv.NextRecord();
            }
        });

        return transaction;
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
        {
            return Enumerable.Empty<Transaction>();
        }

        // CsvReader's GetRecordsAsync is efficient.
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = await csv.GetRecordsAsync<Transaction>().ToListAsync();
        return records;
    }

    public async Task<Transaction> GetByIdAsync(int id)
    {
        var transactions = await GetAllAsync();
        return transactions.FirstOrDefault(t => t.Id == id);
    }
}
