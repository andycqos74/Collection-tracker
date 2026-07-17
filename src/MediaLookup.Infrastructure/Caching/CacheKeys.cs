using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;

namespace MediaLookup.Infrastructure.Caching;

/// <summary>Builds the normalised keys used to index the media cache.</summary>
public static class CacheKeys
{
    /// <summary>All identifier keys populated on an item (e.g. "isbn13:9780…").</summary>
    public static IEnumerable<string> IdentifierKeys(MediaIdentifiers id)
    {
        if (id.Isbn13 is not null) yield return $"isbn13:{id.Isbn13}";
        if (id.Isbn10 is not null) yield return $"isbn10:{id.Isbn10}";
        if (id.Upc is not null) yield return $"upc:{id.Upc}";
        if (id.Ean is not null) yield return $"ean:{id.Ean}";
        if (id.TmdbId is not null) yield return $"tmdb:{id.TmdbId}";
        if (id.ImdbId is not null) yield return $"imdb:{id.ImdbId}";
        if (id.TvmazeId is not null) yield return $"tvmaze:{id.TvmazeId}";
        if (id.IgdbId is not null) yield return $"igdb:{id.IgdbId}";
        if (id.RawgId is not null) yield return $"rawg:{id.RawgId}";
        if (id.ComicVineId is not null) yield return $"comicvine:{id.ComicVineId}";
    }

    /// <summary>A stable key for a text search (category + normalised query text).</summary>
    public static string ForQuery(MediaSearchQuery query)
    {
        var category = query.Category?.ToString().ToLowerInvariant() ?? "all";
        var normalised = query.Query.Trim().ToLowerInvariant();
        return $"query:{category}:{normalised}";
    }
}
