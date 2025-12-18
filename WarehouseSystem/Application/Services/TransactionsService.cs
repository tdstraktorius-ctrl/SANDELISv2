using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using Application.DTOs;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace Application.Services
{
    public class TransactionsService : ITransactionsService
    {
        private readonly ITransactionsRepository _transactionsRepository;
        private readonly ITransactionItemsRepository _transactionItemsRepository;
        private readonly IInventoryItemRepository _inventoryItemRepository;
        private readonly ICustomersRepository _customersRepository;
        private readonly IConfiguration _configuration;

        public TransactionsService(
            ITransactionsRepository transactionsRepository,
            ITransactionItemsRepository transactionItemsRepository,
            IInventoryItemRepository inventoryItemRepository,
            ICustomersRepository customersRepository,
            IConfiguration configuration)
        {
            _transactionsRepository = transactionsRepository;
            _transactionItemsRepository = transactionItemsRepository;
            _inventoryItemRepository = inventoryItemRepository;
            _customersRepository = customersRepository;
            _configuration = configuration;
        }

        public async Task<Transaction> CreateTransactionAsync(int customerId, int siteId, string pin, IEnumerable<Guid> inventoryItemIds, string transactionType, string confirmationType, string? signatureData)
        {
            // 1. Validate Confirmation (PIN or Signature)
            var normalizedConfirmationType = confirmationType.ToLowerInvariant();
            if (normalizedConfirmationType == "pin")
            {
                var customer = _customersRepository.Get(customerId);
                if (customer == null || !BCrypt.Net.BCrypt.Verify(pin, customer.HashedPin))
                {
                    throw new AuthenticationException("Invalid PIN.");
                }
            }
            else if (normalizedConfirmationType == "signature")
            {
                if (string.IsNullOrWhiteSpace(signatureData))
                {
                    throw new InvalidOperationException("Signature data is required for signature confirmation.");
                }
            }
            else
            {
                throw new InvalidOperationException("Invalid confirmation type. Must be 'pin' or 'signature'.");
            }

            var normalizedTransactionType = transactionType.ToLowerInvariant();
            if (normalizedTransactionType != "take" && normalizedTransactionType != "return")
            {
                throw new InvalidOperationException("Invalid transaction type. Must be 'take' or 'return'.");
            }

            // 2. Validate Inventory Items and prepare updates
            var itemsToUpdate = new List<InventoryItem>();
            foreach (var itemId in inventoryItemIds)
            {
                var item = await _inventoryItemRepository.GetAsync(itemId);
                if (item == null)
                {
                    throw new InvalidOperationException($"Inventory item with ID {itemId} not found.");
                }

                if (normalizedTransactionType == "take")
                {
                    if (item.Status != InventoryItemStatus.InStock)
                    {
                        throw new InvalidOperationException($"Item {item.Id} is not in stock.");
                    }
                    item.Status = InventoryItemStatus.Taken;
                }
                else // "return"
                {
                    if (item.Status != InventoryItemStatus.Taken)
                    {
                        throw new InvalidOperationException($"Item {item.Id} was not taken.");
                    }
                    item.Status = InventoryItemStatus.InStock;
                }
                itemsToUpdate.Add(item);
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

            var transactionItems = inventoryItemIds.Select(itemId => new TransactionItem
            {
                TransactionId = newTransactionId,
                InventoryItemId = itemId
            }).ToList();

            // 4. Handle Signature Saving
            if (normalizedConfirmationType == "signature")
            {
                var storagePath = _configuration.GetValue<string>("StoragePaths:Signatures");
                if (string.IsNullOrWhiteSpace(storagePath))
                {
                    throw new InvalidOperationException("Signature storage path is not configured.");
                }
                Directory.CreateDirectory(storagePath);
                var base64Data = signatureData!.Contains(',') ? signatureData.Split(',')[1] : signatureData;
                var fileBytes = Convert.FromBase64String(base64Data);
                var fileName = $"{newTransactionId}_{DateTime.UtcNow:yyyyMMddHHmmss}.png";
                var filePath = Path.Combine(storagePath, fileName);
                await File.WriteAllBytesAsync(filePath, fileBytes);
                transaction.SignatureFilePath = filePath;
            }

            // 5. Persist changes
            await _transactionsRepository.AddAsync(transaction);
            await _transactionItemsRepository.AddRangeAsync(transactionItems);

            foreach (var item in itemsToUpdate)
            {
                await _inventoryItemRepository.UpdateAsync(item);
            }

            return transaction;
        }

        public async Task<Transaction> CreateSelfCheckoutTransactionAsync(int customerId, int siteId, Guid inventoryItemId)
        {
            var item = await _inventoryItemRepository.GetAsync(inventoryItemId);
            if (item == null)
            {
                throw new InvalidOperationException($"Inventory item with ID {inventoryItemId} not found.");
            }
            if (item.Status != InventoryItemStatus.InStock)
            {
                throw new InvalidOperationException($"Item {item.Id} is not in stock.");
            }
            item.Status = InventoryItemStatus.Taken;

            var allTransactions = await _transactionsRepository.GetAllAsync();
            var newTransactionId = allTransactions.Any() ? allTransactions.Max(t => t.Id) + 1 : 1;

            var transaction = new Transaction
            {
                Id = newTransactionId,
                CustomerId = customerId,
                SiteId = siteId,
                Timestamp = DateTime.UtcNow,
                TransactionType = "take"
            };

            var transactionItem = new TransactionItem
            {
                TransactionId = newTransactionId,
                InventoryItemId = inventoryItemId
            };

            await _transactionsRepository.AddAsync(transaction);
            await _transactionItemsRepository.AddRangeAsync(new List<TransactionItem> { transactionItem });
            await _inventoryItemRepository.UpdateAsync(item);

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

        public async Task<Transaction> CreateSelfCheckoutTransactionAsync(int customerId, int siteId, List<int> productIds)
        {
            var inventoryItems = new List<InventoryItem>();
            foreach (var productId in productIds)
            {
                var item = await _inventoryItemRepository.GetAvailableItemByProductId(productId);
                if (item == null)
                {
                    throw new InvalidOperationException($"No available inventory item found for product ID {productId}.");
                }
                inventoryItems.Add(item);
            }

            var transaction = await CreateTransactionAsync(customerId, siteId, string.Empty, inventoryItems.Select(i => i.Id), "take", "none", null);

            return transaction;
        }

        public async Task<Transaction> CreateWarehouseTransactionAsync(int siteId, string transactionType, List<TransactionItemDto> items)
        {
            var allTransactions = await _transactionsRepository.GetAllAsync();
            var newTransactionId = allTransactions.Any() ? allTransactions.Max(t => t.Id) + 1 : 1;

            var transaction = new Transaction
            {
                Id = newTransactionId,
                SiteId = siteId,
                Timestamp = DateTime.UtcNow,
                TransactionType = transactionType,
                CustomerId = -1, // No specific customer for warehouse ops
            };

            var transactionItems = new List<TransactionItem>();

            foreach (var itemDto in items)
            {
                if (transactionType.Equals("receive", StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = 0; i < itemDto.Quantity; i++)
                    {
                        var inventoryItem = new InventoryItem
                        {
                            Id = Guid.NewGuid(),
                            ProductId = itemDto.ProductId,
                            DateOfReceipt = DateTime.UtcNow,
                            QRCode = Guid.NewGuid().ToString(), // Generate a unique QR code
                            Status = InventoryItemStatus.InStock
                        };
                        await _inventoryItemRepository.AddAsync(inventoryItem);

                        transactionItems.Add(new TransactionItem
                        {
                            TransactionId = newTransactionId,
                            InventoryItemId = inventoryItem.Id
                        });
                    }
                }
                else if (transactionType.Equals("pick", StringComparison.OrdinalIgnoreCase))
                {
                    var availableItems = await _inventoryItemRepository.GetAvailableItemsByProductId(itemDto.ProductId, itemDto.Quantity);
                    if (availableItems.Count() < itemDto.Quantity)
                    {
                        throw new InvalidOperationException($"Not enough stock for product ID {itemDto.ProductId}.");
                    }

                    foreach (var invItem in availableItems)
                    {
                        invItem.Status = InventoryItemStatus.Taken;
                        await _inventoryItemRepository.UpdateAsync(invItem);
                        transactionItems.Add(new TransactionItem { TransactionId = newTransactionId, InventoryItemId = invItem.Id });
                    }
                }
                else if (transactionType.Equals("return", StringComparison.OrdinalIgnoreCase))
                {
                     var takenItems = await _inventoryItemRepository.GetTakenItemsByProductId(itemDto.ProductId, itemDto.Quantity);
                    if (takenItems.Count() < itemDto.Quantity)
                    {
                        throw new InvalidOperationException($"Not enough taken items to be returned for product ID {itemDto.ProductId}.");
                    }

                    foreach (var invItem in takenItems)
                    {
                        invItem.Status = InventoryItemStatus.InStock;
                        await _inventoryItemRepository.UpdateAsync(invItem);
                        transactionItems.Add(new TransactionItem { TransactionId = newTransactionId, InventoryItemId = invItem.Id });
                    }
                }
            }

            await _transactionsRepository.AddAsync(transaction);
            await _transactionItemsRepository.AddRangeAsync(transactionItems);

            return transaction;
        }
    }
}
