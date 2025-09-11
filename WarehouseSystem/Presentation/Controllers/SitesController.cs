using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

using Domain.Constants;

[ApiController]
[Route("sites")]
[Authorize]
public class SitesController(ISitesService sitesService) : Controller
{
    private readonly ISitesService _sitesService = sitesService;

    [HttpGet("{id}")]
    [Authorize(Policy = Permissions.Sites.View)]
    public IActionResult Get(long id)
    {
        var site = _sitesService.Get(id);
        return Ok(site);
    }

    [HttpGet()]
    [Authorize(Policy = Permissions.Sites.View)]
    public IActionResult List()
    {
        var sites = _sitesService.List();
        return Ok(sites);
    }

    [HttpPost()]
    [Authorize(Policy = Permissions.Sites.Create)]
    public IActionResult Create(Site site)
    {
        var newSite = _sitesService.Create(site);
        return Ok(newSite);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.Sites.Edit)]
    public async Task<IActionResult> Update(int id, Site site)
    {
        if (id != site.Id)
        {
            return BadRequest();
        }
        await _sitesService.UpdateAsync(site);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.Sites.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        await _sitesService.DeleteAsync(id);
        return NoContent();
    }
}
