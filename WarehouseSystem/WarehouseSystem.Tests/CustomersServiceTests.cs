using Application.Services;
using Application.Services.Interfaces;
using Domain.Models;
using FluentAssertions;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests;

public class CustomersServiceTests
{
    private readonly Mock<ICustomersRepository> _customersRepositoryMock;
    private readonly ICustomersService _customersService;

    public CustomersServiceTests()
    {
        _customersRepositoryMock = new Mock<ICustomersRepository>();
        _customersService = new CustomersService(_customersRepositoryMock.Object);
    }

    [Fact]
    public void Get_ShouldReturnCustomer_WhenCustomerExists()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test" };
        _customersRepositoryMock.Setup(r => r.Get(customer.Id)).Returns(customer);

        // Act
        var result = _customersService.Get(customer.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(customer);
    }

    [Fact]
    public void List_ShouldReturnAllCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Test1" },
            new Customer { Id = 2, Name = "Test2" }
        };
        _customersRepositoryMock.Setup(r => r.List()).Returns(customers);

        // Act
        var result = _customersService.List();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(customers);
    }

    [Fact]
    public void Create_ShouldReturnCreatedCustomer()
    {
        // Arrange
        var customerToCreate = new Customer { Name = "New Customer" };
        var createdCustomer = new Customer { Id = 3, Name = "New Customer" };
        _customersRepositoryMock.Setup(r => r.Create(customerToCreate)).Returns(createdCustomer);

        // Act
        var result = _customersService.Create(customerToCreate);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(createdCustomer);
    }
}
