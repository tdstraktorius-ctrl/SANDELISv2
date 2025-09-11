using Domain.Models;

namespace Application.Services.Interfaces;

using System.Threading.Tasks;

public interface ISitesService
{
    public Site Get(long id);
    public List<Site> List();
    public Site Create(Site site);
    Task UpdateAsync(Site site);
    Task DeleteAsync(int id);
}