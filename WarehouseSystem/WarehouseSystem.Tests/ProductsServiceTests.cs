using Application.Services;
using Application.Services.Interfaces;
using Domain.Models;
using FluentAssertions;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests;

public class ProductsServiceTests
{
    private readonly Mock<IProductsRepository> _productsRepositoryMock;
    private readonly IProductsService _productsService;

    public ProductsServiceTests()
    {
        _productsRepositoryMock = new Mock<IProductsRepository>();
        _productsService = new ProductsService(_productsRepositoryMock.Object);
    }

    [Fact]
    public void Get_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test Product" };
        _productsRepositoryMock.Setup(r => r.Get(product.Id)).Returns(product);

        // Act
        var result = _productsService.Get(product.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(product);
    }

    [Fact]
    public void List_ShouldReturnAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product 1" },
            new Product { Id = 2, Name = "Test Product 2" }
        };
        _productsRepositoryMock.Setup(r => r.List()).Returns(products);

        // Act
        var result = _productsService.List();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(products);
    }

    [Fact]
    public void Create_ShouldReturnCreatedProduct()
    {
        // Arrange
        var productToCreate = new Product { Name = "New Product" };
        var createdProduct = new Product { Id = 3, Name = "New Product" };
        _productsRepositoryMock.Setup(r => r.Create(productToCreate)).Returns(createdProduct);

        // Act
        var result = _productsService.Create(productToCreate);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(createdProduct);
    }
}
