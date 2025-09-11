using System.Net;
using System.Net.Http.Json;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Newtonsoft.Json;

namespace WarehouseSystem.Tests
{
    public class CustomersControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public CustomersControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_Customer_ShouldReturnOk()
        {
            // Arrange
            var customerId = 1;
            var expectedCustomer = new Customer { Id = customerId, Name = "Test Customer" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ICustomersRepository>();
                    mockRepository.Setup(repo => repo.Get(customerId)).Returns(expectedCustomer);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync($"/customers/{customerId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedCustomer = JsonConvert.DeserializeObject<Customer>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedCustomer);
            Assert.Equal(expectedCustomer.Name, returnedCustomer.Name);
        }

        [Fact]
        public async Task List_Customers_ShouldReturnOk()
        {
            // Arrange
            var expectedCustomers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Test Customer 1" },
                new Customer { Id = 2, Name = "Test Customer 2" }
            };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ICustomersRepository>();
                    mockRepository.Setup(repo => repo.List()).Returns(expectedCustomers);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/customers");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Post_Customer_ShouldReturnOk()
        {
            // Arrange
            var customerToCreate = new Customer { Name = "New Customer" };
            var createdCustomer = new Customer { Id = 3, Name = "New Customer" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ICustomersRepository>();
                    mockRepository.Setup(repo => repo.Create(It.IsAny<Customer>())).Returns(createdCustomer);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.PostAsJsonAsync("/customers", customerToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedCustomer = JsonConvert.DeserializeObject<Customer>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedCustomer);
            Assert.Equal(createdCustomer.Name, returnedCustomer.Name);
        }
    }
}
