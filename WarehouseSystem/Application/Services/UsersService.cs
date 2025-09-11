using Application.Services.Interfaces;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _usersRepository;

        public UsersService(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        public async Task<User> CreateAsync(User user, string password)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

            if (user.Role == "Salesman")
            {
                var permissions = !string.IsNullOrWhiteSpace(user.Permissions)
                    ? user.Permissions.Split(',').Select(p => p.Trim()).ToList()
                    : new List<string>();

                if (!permissions.Contains(Domain.Constants.Permissions.Reports.View))
                {
                    permissions.Add(Domain.Constants.Permissions.Reports.View);
                    user.Permissions = string.Join(",", permissions);
                }
            }

            return await _usersRepository.AddAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _usersRepository.GetByIdAsync(id);
            if (user != null)
            {
                await _usersRepository.DeleteAsync(id); // Assuming DeleteAsync exists in repo
            }
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _usersRepository.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _usersRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            // This assumes the incoming user object has all fields set correctly.
            // Password hash should not be updated here unless a password change is intended.
            await _usersRepository.UpdateAsync(user); // Assuming UpdateAsync exists in repo
        }

        public async Task AssignPermissionAsync(int userId, string permission)
        {
            var user = await _usersRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found.");

            var permissions = !string.IsNullOrWhiteSpace(user.Permissions)
                ? user.Permissions.Split(',').Select(p => p.Trim()).ToList()
                : new List<string>();

            if (!permissions.Contains(permission))
            {
                permissions.Add(permission);
                user.Permissions = string.Join(",", permissions);
                await _usersRepository.UpdateAsync(user);
            }
        }

        public async Task RevokePermissionAsync(int userId, string permission)
        {
            var user = await _usersRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found.");

            if (!string.IsNullOrWhiteSpace(user.Permissions))
            {
                var permissions = user.Permissions.Split(',').Select(p => p.Trim()).ToList();
                if (permissions.Remove(permission))
                {
                    user.Permissions = string.Join(",", permissions);
                    await _usersRepository.UpdateAsync(user);
                }
            }
        }
    }
}
