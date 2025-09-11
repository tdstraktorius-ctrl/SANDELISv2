using Application.Services;
using Application.Services.Interfaces;
using Domain.Models;
using FluentAssertions;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests;

public class SitesServiceTests
{
    private readonly Mock<ISitesRepository> _sitesRepositoryMock;
    private readonly ISitesService _sitesService;

    public SitesServiceTests()
    {
        _sitesRepositoryMock = new Mock<ISitesRepository>();
        _sitesService = new SitesService(_sitesRepositoryMock.Object);
    }

    [Fact]
    public void Get_ShouldReturnSite_WhenSiteExists()
    {
        // Arrange
        var site = new Site { Id = 1, Name = "Test Site" };
        _sitesRepositoryMock.Setup(r => r.Get(site.Id)).Returns(site);

        // Act
        var result = _sitesService.Get(site.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(site);
    }

    [Fact]
    public void List_ShouldReturnAllSites()
    {
        // Arrange
        var sites = new List<Site>
        {
            new Site { Id = 1, Name = "Test Site 1" },
            new Site { Id = 2, Name = "Test Site 2" }
        };
        _sitesRepositoryMock.Setup(r => r.List()).Returns(sites);

        // Act
        var result = _sitesService.List();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(sites);
    }

    [Fact]
    public void Create_ShouldReturnCreatedSite()
    {
        // Arrange
        var siteToCreate = new Site { Name = "New Site" };
        var createdSite = new Site { Id = 3, Name = "New Site" };
        _sitesRepositoryMock.Setup(r => r.Create(siteToCreate)).Returns(createdSite);

        // Act
        var result = _sitesService.Create(siteToCreate);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(createdSite);
    }
}
