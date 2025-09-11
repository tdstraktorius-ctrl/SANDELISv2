using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class TransactionItemsRepository : ITransactionItemsRepository
    {
        private const string _filePath = "C:\\Test\\transaction_items.csv";
        private static readonly object _fileLock = new object();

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
