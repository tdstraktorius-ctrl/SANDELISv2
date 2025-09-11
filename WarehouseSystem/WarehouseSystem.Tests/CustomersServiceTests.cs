using Application.Services;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests
{
    public class CustomersServiceTests
    {
        private readonly Mock<ICustomersRepository> _customersRepositoryMock;
        private readonly CustomersService _customersService;

        public CustomersServiceTests()
        {
            _customersRepositoryMock = new Mock<ICustomersRepository>();
            _customersService = new CustomersService(_customersRepositoryMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnCustomer_WhenCustomerExists()
        {
            // Arrange
            var customerId = 1;
            var expectedCustomer = new Customer { Id = customerId, Name = "Test Customer" };
            _customersRepositoryMock.Setup(repo => repo.Get(customerId)).Returns(expectedCustomer);

            // Act
            var result = _customersService.Get(customerId);

            // Assert
            Assert.Equal(expectedCustomer, result);
        }

        [Fact]
        public void List_ShouldReturnAllCustomers()
        {
            // Arrange
            var expectedCustomers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Test Customer 1" },
                new Customer { Id = 2, Name = "Test Customer 2" }
            };
            _customersRepositoryMock.Setup(repo => repo.List()).Returns(expectedCustomers);

            // Act
            var result = _customersService.List();

            // Assert
            Assert.Equal(expectedCustomers, result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedCustomer()
        {
            // Arrange
            var customerToCreate = new Customer { Name = "New Customer" };
            var createdCustomer = new Customer { Id = 3, Name = "New Customer" };
            _customersRepositoryMock.Setup(repo => repo.Create(customerToCreate)).Returns(createdCustomer);

            // Act
            var result = _customersService.Create(customerToCreate);

            // Assert
            Assert.Equal(createdCustomer, result);
        }
    }
}
