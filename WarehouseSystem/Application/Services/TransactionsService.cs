using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class TransactionsService : ITransactionsService
{
    private readonly ITransactionsRepository _transactionsRepository;
    private readonly IProductsRepository _productsRepository;

    public TransactionsService(ITransactionsRepository transactionsRepository, IProductsRepository productsRepository)
    {
        _transactionsRepository = transactionsRepository;
        _productsRepository = productsRepository;
    }

    public async Task CreateTransactionAsync(IEnumerable<TransactionItemRequest> itemRequests)
    {
        // Check for stock and product existence first (CIKLAS 6)
        foreach (var itemRequest in itemRequests)
        {
            var product = _productsRepository.Get(itemRequest.ProductId);
            if (product == null)
            {
                throw new Exception($"Product with ID {itemRequest.ProductId} not found."); // Should be a more specific, catchable exception
            }
            if (product.Quantity < itemRequest.Quantity)
            {
                throw new Exception($"Insufficient stock for product {product.Name}. Requested: {itemRequest.Quantity}, Available: {product.Quantity}");
            }
        }

        // All checks passed, proceed with transaction
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            TransactionType = "take",
            Timestamp = DateTime.UtcNow
        };

        var transactionItems = new List<TransactionItem>();
        foreach (var itemRequest in itemRequests)
        {
            var transactionItem = new TransactionItem
            {
                TransactionId = transaction.Id,
                ProductId = itemRequest.ProductId,
                Quantity = itemRequest.Quantity
            };
            transactionItems.Add(transactionItem);
        }
        transaction.Items = transactionItems;

        await _transactionsRepository.AddAsync(transaction);

        // Update stock for each product
        foreach (var item in transaction.Items)
        {
            var product = _productsRepository.Get(item.ProductId);
            var newQuantity = product.Quantity - item.Quantity;
            await _productsRepository.UpdateStockAsync(item.ProductId, newQuantity);
        }
    }

    public async Task<IEnumerable<TransactionHistoryRecord>> GetTransactionsHistoryAsync()
    {
        var transactionData = await _transactionsRepository.GetAllAsync();

        var historyRecords = transactionData.Select(td => new TransactionHistoryRecord(
            td.TransactionId,
            td.TransactionType,
            td.Timestamp,
            td.ProductId,
            td.Quantity
        ));

        return historyRecords;
    }
}
