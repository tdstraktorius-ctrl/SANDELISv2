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
    public class SitesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public SitesControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_Site_ShouldReturnOk()
        {
            // Arrange
            var siteId = 1;
            var expectedSite = new Site { Id = siteId, Name = "Test Site" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ISitesRepository>();
                    mockRepository.Setup(repo => repo.Get(siteId)).Returns(expectedSite);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync($"/sites/{siteId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedSite = JsonConvert.DeserializeObject<Site>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedSite);
            Assert.Equal(expectedSite.Name, returnedSite.Name);
        }

        [Fact]
        public async Task List_Sites_ShouldReturnOk()
        {
            // Arrange
            var expectedSites = new List<Site>
            {
                new Site { Id = 1, Name = "Test Site 1" },
                new Site { Id = 2, Name = "Test Site 2" }
            };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ISitesRepository>();
                    mockRepository.Setup(repo => repo.List()).Returns(expectedSites);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/sites");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Post_Site_ShouldReturnOk()
        {
            // Arrange
            var siteToCreate = new Site { Name = "New Site" };
            var createdSite = new Site { Id = 3, Name = "New Site" };

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    var mockRepository = new Mock<ISitesRepository>();
                    mockRepository.Setup(repo => repo.Create(It.IsAny<Site>())).Returns(createdSite);
                    services.AddSingleton(mockRepository.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.PostAsJsonAsync("/sites", siteToCreate);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var returnedSite = JsonConvert.DeserializeObject<Site>(await response.Content.ReadAsStringAsync());
            Assert.NotNull(returnedSite);
            Assert.Equal(createdSite.Name, returnedSite.Name);
        }
    }
}
