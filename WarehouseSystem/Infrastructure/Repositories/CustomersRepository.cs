using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories;

public class CustomersRepository : ICustomersRepository
{
    private readonly string _filePath;

    public CustomersRepository(IConfiguration configuration)
    {
        _filePath = configuration.GetValue<string>("CsvFilePaths:Customers")
            ?? throw new ArgumentNullException(nameof(configuration), "Customers CSV file path is not configured.");
    }

    public Customer Get(long id)
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var customers = csv.GetRecords<Customer>().ToList();

        return customers.FirstOrDefault(customer => customer.Id == id);
    }

    public List<Customer> List()
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var customers = csv.GetRecords<Customer>().ToList();

        return customers;
    }

    public Customer Create(Customer customer)
    {
        using var writer = new StreamWriter(_filePath, append: true);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        if (new FileInfo(_filePath).Length == 0)
        {
            csv.WriteHeader<Customer>();
            csv.NextRecord();
        }

        csv.WriteRecord(customer);
        csv.NextRecord();

        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        await Task.Run(() =>
        {
            var customers = List();
            var customerToUpdate = customers.FirstOrDefault(c => c.Id == customer.Id);
            if (customerToUpdate != null)
            {
                customerToUpdate.Name = customer.Name;
                customerToUpdate.HashedPin = customer.HashedPin;

                using var writer = new StreamWriter(_filePath, append: false);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(customers);
            }
        });
    }

    public async Task DeleteAsync(int id)
    {
        await Task.Run(() =>
        {
            var customers = List();
            var customerToDelete = customers.FirstOrDefault(c => c.Id == id);
            if (customerToDelete != null)
            {
                customers.Remove(customerToDelete);
                using var writer = new StreamWriter(_filePath, append: false);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(customers);
            }
        });
    }
}
