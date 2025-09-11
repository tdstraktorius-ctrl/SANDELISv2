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
    public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ProductsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_Product_ShouldReturnOk()
        {
            // Arrange
            var productId = 1;
            var expectedProduct = new Product { Id = productId, Name = "Test Product" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<IProductsRepository>();
                    mockRepository.Setup(repo => repo.Get(productId)).Returns(expectedProduct);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync($"/products/{productId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedProduct = JsonConvert.DeserializeObject<Product>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedProduct);
            Assert.Equal(expectedProduct.Name, returnedProduct.Name);
        }

        [Fact]
        public async Task List_Products_ShouldReturnOk()
        {
            // Arrange
            var expectedProducts = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product 1" },
                new Product { Id = 2, Name = "Test Product 2" }
            };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<IProductsRepository>();
                    mockRepository.Setup(repo => repo.List()).Returns(expectedProducts);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/products");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Post_Product_ShouldReturnOk()
        {
            // Arrange
            var productToCreate = new Product { Name = "New Product" };
            var createdProduct = new Product { Id = 3, Name = "New Product" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<IProductsRepository>();
                    mockRepository.Setup(repo => repo.Create(It.IsAny<Product>())).Returns(createdProduct);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.PostAsJsonAsync("/products", productToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedProduct = JsonConvert.DeserializeObject<Product>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedProduct);
            Assert.Equal(createdProduct.Name, returnedProduct.Name);
        }
    }
}
