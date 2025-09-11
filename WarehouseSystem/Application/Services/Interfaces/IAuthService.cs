using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string username, string password);
    }
}
