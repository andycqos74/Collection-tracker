using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediaLookup.Api.Controllers;

/// <summary>Backs <c>GET /api/item/{internalId}</c> (§7) — reads from cache.</summary>
[ApiController]
[Route("api/item")]
public sealed class ItemController : ControllerBase
{
    private readonly IMediaLookupService _lookup;

    public ItemController(IMediaLookupService lookup) => _lookup = lookup;

    [HttpGet("{internalId:guid}")]
    [ProducesResponseType(typeof(MediaItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MediaItem>> Get(Guid internalId, CancellationToken cancellationToken)
    {
        var item = await _lookup.GetItemAsync(internalId, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }
}
