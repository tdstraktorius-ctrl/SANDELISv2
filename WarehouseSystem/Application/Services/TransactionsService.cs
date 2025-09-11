using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace Application.Services;

public class TransactionsService : ITransactionsService
{
    private readonly ITransactionsRepository _transactionsRepository;
    private readonly IProductsRepository _productsRepository;
    private readonly ICustomersRepository _customersRepository;

    public TransactionsService(
        ITransactionsRepository transactionsRepository,
        IProductsRepository productsRepository,
        ICustomersRepository customersRepository)
    {
        _transactionsRepository = transactionsRepository;
        _productsRepository = productsRepository;
        _customersRepository = customersRepository;
    }

    public async Task CreateTransactionAsync(CreateTransactionRequest request)
    {
        // Step 1: Validate PIN (CIKLAS 4)
        var customer = _customersRepository.Get(request.CustomerId); // Assuming ICustomersRepository is still sync
        if (customer == null)
        {
            throw new AuthenticationException("Invalid customer.");
        }

        if (string.IsNullOrEmpty(customer.HashedPin) || !BCrypt.Net.BCrypt.Verify(request.Pin, customer.HashedPin))
        {
            throw new AuthenticationException("Invalid PIN.");
        }

        // Step 2: Check for stock and product existence (CIKLAS 6)
        foreach (var itemRequest in request.Items)
        {
            var product = await _productsRepository.GetAsync(itemRequest.ProductId);
            if (product == null)
            {
                throw new Exception($"Product with ID {itemRequest.ProductId} not found.");
            }
            if (product.Quantity < itemRequest.Quantity)
            {
                throw new Exception($"Insufficient stock for product {product.Name}. Requested: {itemRequest.Quantity}, Available: {product.Quantity}");
            }
        }

        // Step 3: All checks passed, proceed with transaction
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            TransactionType = "take",
            Timestamp = DateTime.UtcNow
        };

        var transactionItems = new List<TransactionItem>();
        foreach (var itemRequest in request.Items)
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

        // Step 4: Update stock for each product
        foreach (var item in transaction.Items)
        {
            var product = await _productsRepository.GetAsync(item.ProductId);
            if (product != null)
            {
                product.Quantity -= item.Quantity;
                await _productsRepository.UpdateAsync(product);
            }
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
