namespace MediaLookup.Domain.Models;

/// <summary>
/// A link to this item on an external source (e.g. TMDB, Open Library).
/// </summary>
public sealed record ExternalUrl(string Source, string Url);
