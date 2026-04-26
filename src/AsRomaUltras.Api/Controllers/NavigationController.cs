using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/navigation")]
public sealed class NavigationController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet("{key}")]
    public async Task<IActionResult> Get(string key, CancellationToken cancellationToken)
    {
        var menu = await siteContentService.GetNavigationMenuAsync(key, cancellationToken);
        return menu is null ? NotFound() : Ok(menu);
    }
}
