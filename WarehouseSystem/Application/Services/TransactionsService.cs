using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace Application.Services
{
    public class TransactionsService : ITransactionsService
    {
        private readonly ITransactionsRepository _transactionsRepository;
        private readonly ITransactionItemsRepository _transactionItemsRepository;
        private readonly IProductsRepository _productsRepository;
        private readonly ICustomersRepository _customersRepository;

        public TransactionsService(
            ITransactionsRepository transactionsRepository,
            ITransactionItemsRepository transactionItemsRepository,
            IProductsRepository productsRepository,
            ICustomersRepository customersRepository)
        {
            _transactionsRepository = transactionsRepository;
            _transactionItemsRepository = transactionItemsRepository;
            _productsRepository = productsRepository;
            _customersRepository = customersRepository;
        }

        public async Task<Transaction> CreateTransactionAsync(int customerId, int siteId, string pin, Dictionary<int, int> items, string transactionType)
        {
            // 1. Validate PIN (Cycle 4)
            var customer = _customersRepository.Get(customerId);
            if (customer == null || !BCrypt.Net.BCrypt.Verify(pin, customer.HashedPin))
            {
                throw new AuthenticationException("Invalid PIN.");
            }

            // Normalize transaction type
            var normalizedTransactionType = transactionType.ToLowerInvariant();
            if (normalizedTransactionType != "take" && normalizedTransactionType != "return")
            {
                throw new InvalidOperationException("Invalid transaction type. Must be 'take' or 'return'.");
            }

            // 2. Validate Stock (Cycle 6) and prepare updates
            var productsToUpdate = new List<Product>();
            foreach (var item in items)
            {
                var product = _productsRepository.Get(item.Key);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {item.Key} not found.");
                }

                if (normalizedTransactionType == "take")
                {
                    if (product.Quantity < item.Value)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Requested: {item.Value}, Available: {product.Quantity}.");
                    }
                    product.Quantity -= item.Value;
                }
                else // "return"
                {
                    product.Quantity += item.Value;
                }

                productsToUpdate.Add(product);
            }

            // 3. Create Transaction and TransactionItems
            var allTransactions = await _transactionsRepository.GetAllAsync();
            var newTransactionId = allTransactions.Any() ? allTransactions.Max(t => t.Id) + 1 : 1;

            var transaction = new Transaction
            {
                Id = newTransactionId,
                CustomerId = customerId,
                SiteId = siteId,
                Timestamp = DateTime.UtcNow,
                TransactionType = normalizedTransactionType
            };

            var transactionItems = items.Select(item => new TransactionItem
            {
                TransactionId = newTransactionId,
                ProductId = item.Key,
                Quantity = item.Value
            }).ToList();

            // 4. Persist changes
            await _transactionsRepository.AddAsync(transaction);
            await _transactionItemsRepository.AddRangeAsync(transactionItems);

            // 5. Update stock in repository
            foreach (var product in productsToUpdate)
            {
                await _productsRepository.UpdateStockAsync(product.Id, product.Quantity);
            }

            return transaction;
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsHistoryAsync()
        {
            return await _transactionsRepository.GetAllAsync();
        }

        public async Task<Transaction> GetTransactionByIdAsync(int id)
        {
            return await _transactionsRepository.GetByIdAsync(id);
        }
    }
}
