using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediaLookup.Api.Controllers;

/// <summary>Backs <c>GET /api/search</c> (§7).</summary>
[ApiController]
[Route("api/search")]
public sealed class SearchController : ControllerBase
{
    private readonly IMediaLookupService _lookup;

    public SearchController(IMediaLookupService lookup) => _lookup = lookup;

    /// <summary>Text search. Omit <paramref name="category"/> to fan out across all categories.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MediaItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MediaItem>>> Search(
        [FromQuery] string q,
        [FromQuery] string? category,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest(new { error = "Query parameter 'q' is required." });
        }

        MediaCategory? parsedCategory = null;
        if (!string.IsNullOrWhiteSpace(category))
        {
            if (!Enum.TryParse<MediaCategory>(category, ignoreCase: true, out var parsed))
            {
                return BadRequest(new { error = $"Unknown category '{category}'. Valid values: book, film, tv, game, comic." });
            }

            parsedCategory = parsed;
        }

        var results = await _lookup.SearchAsync(
            new MediaSearchQuery { Query = q, Category = parsedCategory },
            cancellationToken);

        return Ok(results);
    }
}
