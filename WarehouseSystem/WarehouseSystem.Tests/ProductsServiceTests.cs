using Application.Services;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductsRepository> _productsRepositoryMock;
        private readonly ProductsService _productsService;

        public ProductsServiceTests()
        {
            _productsRepositoryMock = new Mock<IProductsRepository>();
            _productsService = new ProductsService(_productsRepositoryMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnProduct_WhenProductExists()
        {
            // Arrange
            var productId = 1;
            var expectedProduct = new Product { Id = productId, Name = "Test Product" };
            _productsRepositoryMock.Setup(repo => repo.Get(productId)).Returns(expectedProduct);

            // Act
            var result = _productsService.Get(productId);

            // Assert
            Assert.Equal(expectedProduct, result);
        }

        [Fact]
        public void List_ShouldReturnAllProducts()
        {
            // Arrange
            var expectedProducts = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product 1" },
                new Product { Id = 2, Name = "Test Product 2" }
            };
            _productsRepositoryMock.Setup(repo => repo.List()).Returns(expectedProducts);

            // Act
            var result = _productsService.List();

            // Assert
            Assert.Equal(expectedProducts, result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedProduct()
        {
            // Arrange
            var productToCreate = new Product { Name = "New Product" };
            var createdProduct = new Product { Id = 3, Name = "New Product" };
            _productsRepositoryMock.Setup(repo => repo.Create(productToCreate)).Returns(createdProduct);

            // Act
            var result = _productsService.Create(productToCreate);

            // Assert
            Assert.Equal(createdProduct, result);
        }
    }
}
