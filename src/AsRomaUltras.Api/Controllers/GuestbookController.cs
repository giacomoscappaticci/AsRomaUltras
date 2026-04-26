using AsRomaUltras.Application.Abstractions;
using AsRomaUltras.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api/guestbook")]
public sealed class GuestbookController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await siteContentService.GetGuestbookEntriesAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateGuestbookEntryRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "DisplayName and Message are required." });
        }

        var created = await siteContentService.AddGuestbookEntryAsync(request, cancellationToken);
        return Ok(created);
    }
}
