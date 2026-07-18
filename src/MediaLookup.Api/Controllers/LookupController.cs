using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediaLookup.Api.Controllers;

/// <summary>Backs <c>GET /api/lookup/barcode</c> and <c>POST /api/lookup/image</c> (§7).</summary>
[ApiController]
[Route("api/lookup")]
public sealed class LookupController : ControllerBase
{
    private const long MaxImageBytes = 10 * 1024 * 1024; // 10 MB

    private readonly IMediaLookupService _lookup;

    public LookupController(IMediaLookupService lookup) => _lookup = lookup;

    /// <summary>Resolve a scanned barcode to ranked candidates.</summary>
    [HttpGet("barcode")]
    [ProducesResponseType(typeof(IReadOnlyList<MediaItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MediaItem>>> Barcode(
        [FromQuery] string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code) || !code.All(char.IsDigit))
        {
            return BadRequest(new { error = "Query parameter 'code' must be a non-empty string of digits." });
        }

        var results = await _lookup.LookupByBarcodeAsync(code, cancellationToken);
        return Ok(results);
    }

    /// <summary>Identify an uploaded image and return ranked candidates.</summary>
    [HttpPost("image")]
    [ProducesResponseType(typeof(IReadOnlyList<MediaItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [RequestSizeLimit(MaxImageBytes)]
    public async Task<ActionResult<IReadOnlyList<MediaItem>>> Image(
        [FromForm] IFormFile? image,
        [FromForm] string? category,
        CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
        {
            return BadRequest(new { error = "A non-empty 'image' file part is required." });
        }

        if (image.Length > MaxImageBytes)
        {
            return BadRequest(new { error = $"Image exceeds the {MaxImageBytes} byte limit." });
        }

        MediaCategory? hint = null;
        if (!string.IsNullOrWhiteSpace(category)
            && Enum.TryParse<MediaCategory>(category, ignoreCase: true, out var parsed))
        {
            hint = parsed;
        }

        await using var stream = new MemoryStream();
        await image.CopyToAsync(stream, cancellationToken);

        var request = new ImageIdentifyRequest
        {
            ImageBytes = stream.ToArray(),
            ContentType = string.IsNullOrWhiteSpace(image.ContentType) ? "application/octet-stream" : image.ContentType,
            CategoryHint = hint,
        };

        var results = await _lookup.LookupByImageAsync(request, cancellationToken);
        return Ok(results);
    }
}
