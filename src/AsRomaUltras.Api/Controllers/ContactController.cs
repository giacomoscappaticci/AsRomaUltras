using AsRomaUltras.Application.Abstractions;
using AsRomaUltras.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AsRomaUltras.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class ContactController(ISiteContentService siteContentService) : ControllerBase
{
    [HttpGet("contact-info")]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var info = await siteContentService.GetContactInfoAsync(cancellationToken);
        return info is null ? NotFound() : Ok(info);
    }

    [HttpPost("contact-messages")]
    public async Task<IActionResult> Post([FromBody] CreateContactMessageRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)
            || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.Subject)
            || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Name, Email, Subject and Message are required." });
        }

        return Ok(await siteContentService.AddContactMessageAsync(request, cancellationToken));
    }
}
