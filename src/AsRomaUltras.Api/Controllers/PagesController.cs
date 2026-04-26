using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/pages")]
public sealed class PagesController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet("{slug}")]
    public async Task<IActionResult> Get(string slug, CancellationToken cancellationToken)
    {
        var page = await siteContentService.GetPageBySlugAsync(slug, cancellationToken);
        return page is null ? NotFound() : Ok(page);
    }
}
