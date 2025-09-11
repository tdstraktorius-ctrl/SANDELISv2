using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

using System.Threading.Tasks;

public interface ICustomersRepository
{
    public Customer Get(long id);
    public List<Customer> List();
    public Customer Create(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(int id);
}