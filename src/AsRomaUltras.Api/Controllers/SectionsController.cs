using AsRomaUltras.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/sections")]
public sealed class SectionsController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await siteContentService.GetSectionsAsync(cancellationToken));
}
