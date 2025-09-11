using Domain.Models;

namespace Infrastructure.Repositories.Interfaces;

using System.Threading.Tasks;

public interface ISitesRepository
{
    public Site Get(long id);
    public List<Site> List();
    public Site Create(Site site);
    Task UpdateAsync(Site site);
    Task DeleteAsync(int id);
}