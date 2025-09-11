using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories
{
    public class TransactionItemsRepository : ITransactionItemsRepository
    {
        private readonly string _filePath;
        private static readonly object _fileLock = new object();

        public TransactionItemsRepository(IConfiguration configuration)
        {
            _filePath = configuration.GetValue<string>("CsvFilePaths:TransactionItems")
                ?? throw new ArgumentNullException(nameof(configuration), "TransactionItems CSV file path is not configured.");
        }

        public async Task AddRangeAsync(IEnumerable<TransactionItem> items)
        {
            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var fileExists = File.Exists(_filePath);
                    using var writer = new StreamWriter(_filePath, append: true);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

                    if (!fileExists || new FileInfo(_filePath).Length == 0)
                    {
                        csv.WriteHeader<TransactionItem>();
                        csv.NextRecord();
                    }

                    csv.WriteRecords(items);
                }
            });
        }
    }
}
