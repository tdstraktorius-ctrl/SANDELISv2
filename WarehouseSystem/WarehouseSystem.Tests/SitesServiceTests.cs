using Application.Services;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Moq;

namespace WarehouseSystem.Tests
{
    public class SitesServiceTests
    {
        private readonly Mock<ISitesRepository> _sitesRepositoryMock;
        private readonly SitesService _sitesService;

        public SitesServiceTests()
        {
            _sitesRepositoryMock = new Mock<ISitesRepository>();
            _sitesService = new SitesService(_sitesRepositoryMock.Object);
        }

        [Fact]
        public void Get_ShouldReturnSite_WhenSiteExists()
        {
            // Arrange
            var siteId = 1;
            var expectedSite = new Site { Id = siteId, Name = "Test Site" };
            _sitesRepositoryMock.Setup(repo => repo.Get(siteId)).Returns(expectedSite);

            // Act
            var result = _sitesService.Get(siteId);

            // Assert
            Assert.Equal(expectedSite, result);
        }

        [Fact]
        public void List_ShouldReturnAllSites()
        {
            // Arrange
            var expectedSites = new List<Site>
            {
                new Site { Id = 1, Name = "Test Site 1" },
                new Site { Id = 2, Name = "Test Site 2" }
            };
            _sitesRepositoryMock.Setup(repo => repo.List()).Returns(expectedSites);

            // Act
            var result = _sitesService.List();

            // Assert
            Assert.Equal(expectedSites, result);
        }

        [Fact]
        public void Create_ShouldReturnCreatedSite()
        {
            // Arrange
            var siteToCreate = new Site { Name = "New Site" };
            var createdSite = new Site { Id = 3, Name = "New Site" };
            _sitesRepositoryMock.Setup(repo => repo.Create(siteToCreate)).Returns(createdSite);

            // Act
            var result = _sitesService.Create(siteToCreate);

            // Assert
            Assert.Equal(createdSite, result);
        }
    }
}
