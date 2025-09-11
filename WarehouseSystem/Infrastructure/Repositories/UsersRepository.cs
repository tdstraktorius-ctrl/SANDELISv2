using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly string _filePath;
        private static readonly object _fileLock = new object();

        public UsersRepository(IConfiguration configuration)
        {
            _filePath = configuration.GetValue<string>("CsvFilePaths:Users")
                ?? throw new System.ArgumentNullException(nameof(configuration), "Users CSV file path is not configured.");
        }

        public async Task<User> AddAsync(User user)
        {
            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var users = ReadUsersFromFile();
                    user.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
                    users.Add(user);
                    WriteUsersToFile(users);
                }
            });
            return user;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var users = ReadUsersFromFile();
                    return users.FirstOrDefault(u => u.Username.Equals(username, System.StringComparison.OrdinalIgnoreCase));
                }
            });
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var users = ReadUsersFromFile();
                    return users.FirstOrDefault(u => u.Id == id);
                }
            });
        }

        private List<User> ReadUsersFromFile()
        {
            if (!File.Exists(_filePath))
            {
                return new List<User>();
            }
            using var reader = new StreamReader(_filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            return csv.GetRecords<User>().ToList();
        }

        private void WriteUsersToFile(List<User> users)
        {
            using var writer = new StreamWriter(_filePath, append: false);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(users);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    return ReadUsersFromFile();
                }
            });
        }

        public async Task UpdateAsync(User user)
        {
            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var users = ReadUsersFromFile();
                    var userToUpdate = users.FirstOrDefault(u => u.Id == user.Id);
                    if (userToUpdate != null)
                    {
                        userToUpdate.Username = user.Username;
                        userToUpdate.Role = user.Role;
                        userToUpdate.Permissions = user.Permissions;
                        // Do not update password hash here unless specifically intended
                        if (!string.IsNullOrWhiteSpace(user.PasswordHash))
                        {
                            userToUpdate.PasswordHash = user.PasswordHash;
                        }
                        WriteUsersToFile(users);
                    }
                }
            });
        }

        public async Task DeleteAsync(int id)
        {
            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var users = ReadUsersFromFile();
                    var userToDelete = users.FirstOrDefault(u => u.Id == id);
                    if (userToDelete != null)
                    {
                        users.Remove(userToDelete);
                        WriteUsersToFile(users);
                    }
                }
            });
        }
    }
}
