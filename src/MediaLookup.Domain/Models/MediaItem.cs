using System.Text.Json.Nodes;

namespace MediaLookup.Domain.Models;

/// <summary>
/// The single unified record produced by every provider and consumed by every
/// client. See §3 of the build plan. The frontend only ever sees this shape.
/// </summary>
public sealed class MediaItem
{
    /// <summary>Stable internal id for cache retrieval via <c>GET /api/item/{internalId}</c>.</summary>
    public Guid InternalId { get; set; } = Guid.NewGuid();

    public MediaCategory Category { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>Normalised title for sorting (articles stripped, lower-cased, etc.).</summary>
    public string SortTitle { get; set; } = string.Empty;

    /// <summary>Issue name, edition, episode title, etc.</summary>
    public string? Subtitle { get; set; }

    public string? Series { get; set; }

    /// <summary>Issue #, season, or volume number within <see cref="Series"/>.</summary>
    public double? SeriesPosition { get; set; }

    public IList<Creator> Creators { get; set; } = new List<Creator>();

    /// <summary>Publisher / studio / label.</summary>
    public string? Publisher { get; set; }

    /// <summary>Full release date when known (ISO-8601 on the wire).</summary>
    public DateTimeOffset? ReleaseDate { get; set; }

    /// <summary>Release year — useful when only a year is known.</summary>
    public int? Year { get; set; }

    public MediaIdentifiers Identifiers { get; set; } = new();

    public string? CoverImageUrl { get; set; }

    public string? Description { get; set; }

    public IList<string> Genres { get; set; } = new List<string>();

    public IList<ExternalUrl> ExternalUrls { get; set; } = new List<ExternalUrl>();

    /// <summary>Which provider produced this record (e.g. "google-books", "stub").</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>0–1 confidence, meaningful for image/barcode-resolved results.</summary>
    public double Confidence { get; set; } = 1.0;

    /// <summary>
    /// The original provider payload, kept for debugging/enrichment only.
    /// Per §8 this is not persisted to the long-term cache.
    /// </summary>
    public JsonObject? RawProviderPayload { get; set; }
}
