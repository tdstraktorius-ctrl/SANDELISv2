using Domain.Models;

namespace Application.Services.Interfaces;

using System.Threading.Tasks;

public interface ICustomersService
{
    public Customer Get(long id);
    public List<Customer> List();
    public Customer Create(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(int id);
}
