using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/matches")]
public sealed class MatchesController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await siteContentService.GetMatchesAsync(cancellationToken));

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var match = await siteContentService.GetMatchBySlugAsync(slug, cancellationToken);
        return match is null ? NotFound() : Ok(match);
    }
}
