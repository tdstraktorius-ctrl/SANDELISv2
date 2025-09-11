using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces;

public interface IProductsService
{
    Task<Product?> GetAsync(long id);
    Task<List<Product>> ListAsync(string? search);
    Task<Product> CreateAsync(Product product);
}