using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/galleries")]
public sealed class GalleriesController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await siteContentService.GetGalleriesAsync(cancellationToken));

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var gallery = await siteContentService.GetGalleryBySlugAsync(slug, cancellationToken);
        return gallery is null ? NotFound() : Ok(gallery);
    }
}
