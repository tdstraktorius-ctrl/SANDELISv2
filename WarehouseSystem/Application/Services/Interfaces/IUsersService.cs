using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IUsersService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User user, string password);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task AssignPermissionAsync(int userId, string permission);
        Task RevokePermissionAsync(int userId, string permission);
    }
}
