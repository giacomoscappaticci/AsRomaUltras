using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/links")]
public sealed class LinksController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await siteContentService.GetLinkGroupsAsync(cancellationToken));
}
