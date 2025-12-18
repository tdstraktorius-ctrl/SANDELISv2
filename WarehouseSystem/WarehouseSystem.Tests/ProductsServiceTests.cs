using Application.Services;
using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace WarehouseSystem.Tests
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductsRepository> _productsRepositoryMock;
        private readonly Mock<IInventoryService> _inventoryServiceMock;
        private readonly Mock<IInventoryItemRepository> _inventoryItemRepositoryMock;
        private readonly ProductsService _productsService;

        public ProductsServiceTests()
        {
            _productsRepositoryMock = new Mock<IProductsRepository>();
            _inventoryServiceMock = new Mock<IInventoryService>();
            _inventoryItemRepositoryMock = new Mock<IInventoryItemRepository>();
            _productsService = new ProductsService(
                _productsRepositoryMock.Object,
                _inventoryServiceMock.Object,
                _inventoryItemRepositoryMock.Object);
        }

        [Fact]
        public async Task Get_ProductExists_ReturnsProduct()
        {
            // Arrange
            var productId = 1;
            var product = new Product { Id = productId, Name = "Test Product" };
            _productsRepositoryMock.Setup(repo => repo.Get(productId)).Returns(product);
            _inventoryServiceMock.Setup(service => service.GetProductQuantity(productId)).ReturnsAsync(10);

            // Act
            var result = await _productsService.Get(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            Assert.Equal(10, result.Quantity);
        }

        [Fact]
        public async Task Get_ProductDoesNotExist_ReturnsNull()
        {
            // Arrange
            var productId = 1;
            _productsRepositoryMock.Setup(repo => repo.Get(productId)).Returns((Product)null);

            // Act
            var result = await _productsService.Get(productId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task List_NoSearch_ReturnsAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", Barcode = "123", LegacyCode = "P1", Description = "Desc 1" },
                new Product { Id = 2, Name = "Product 2", Barcode = "456", LegacyCode = "P2", Description = "Desc 2" }
            };
            _productsRepositoryMock.Setup(repo => repo.List()).Returns(products);
            _inventoryServiceMock.Setup(service => service.GetProductQuantity(It.IsAny<int>())).ReturnsAsync(5);

            // Act
            var result = await _productsService.List();

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task List_WithSearch_ReturnsFilteredProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Apple", Barcode = "123", LegacyCode = "P1", Description = "Fruit" },
                new Product { Id = 2, Name = "Banana", Barcode = "456", LegacyCode = "P2", Description = "Fruit" }
            };
            _productsRepositoryMock.Setup(repo => repo.List()).Returns(products);
            _inventoryServiceMock.Setup(service => service.GetProductQuantity(It.IsAny<int>())).ReturnsAsync(5);

            // Act
            var result = await _productsService.List("Apple");

            // Assert
            Assert.Single(result);
            Assert.Equal("Apple", result.First().Name);
        }

        [Fact]
        public void Create_ValidProduct_ReturnsProduct()
        {
            // Arrange
            var product = new Product { Name = "New Product" };
            _productsRepositoryMock.Setup(repo => repo.Create(product)).Returns(product);

            // Act
            var result = _productsService.Create(product);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("New Product", result.Name);
            _productsRepositoryMock.Verify(repo => repo.Create(product), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ValidProduct_CallsRepositoryUpdate()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Updated Product" };

            // Act
            await _productsService.UpdateAsync(product);

            // Assert
            _productsRepositoryMock.Verify(repo => repo.UpdateAsync(product), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ValidId_CallsRepositoryDelete()
        {
            // Arrange
            var productId = 1;
            var inventoryItem1Id = Guid.NewGuid();
            var inventoryItem2Id = Guid.NewGuid();
            var inventoryItems = new List<InventoryItem>
            {
                new InventoryItem { Id = inventoryItem1Id, ProductId = productId },
                new InventoryItem { Id = inventoryItem2Id, ProductId = productId }
            };
            _inventoryServiceMock.Setup(service => service.GetItemsByProduct(productId)).ReturnsAsync(inventoryItems);

            // Act
            await _productsService.DeleteAsync(productId);

            // Assert
            _inventoryItemRepositoryMock.Verify(repo => repo.DeleteAsync(inventoryItem1Id), Times.Once);
            _inventoryItemRepositoryMock.Verify(repo => repo.DeleteAsync(inventoryItem2Id), Times.Once);
            _productsRepositoryMock.Verify(repo => repo.DeleteAsync(productId), Times.Once);
        }
    }
}
