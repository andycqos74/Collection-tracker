using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// STAGE 2 (enrich): a category metadata provider. Google Books, TMDB, TVmaze,
/// IGDB, Comic Vine and their fallbacks each implement this. Category logic
/// never calls a vendor SDK directly — only this interface (see §2).
/// </summary>
public interface IMetadataProvider
{
    /// <summary>Stable provider key used in logs and <see cref="MediaItem.Source"/>.</summary>
    string Name { get; }

    /// <summary>The category this provider serves.</summary>
    MediaCategory Category { get; }

    /// <summary>
    /// Relative priority within a category. Lower runs first; fallbacks use
    /// higher numbers so the cascade tries the primary before them.
    /// </summary>
    int Priority { get; }

    /// <summary>Free-text search returning ranked candidates, best first.</summary>
    Task<IReadOnlyList<MediaItem>> SearchAsync(MediaSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Direct lookup by a known identifier (ISBN, provider id, ...).
    /// Returns null when the provider cannot resolve it.
    /// </summary>
    Task<MediaItem?> GetByIdentifierAsync(MediaIdentifiers identifiers, CancellationToken cancellationToken = default);
}
