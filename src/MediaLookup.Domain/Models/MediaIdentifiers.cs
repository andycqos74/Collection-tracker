namespace MediaLookup.Domain.Models;

/// <summary>
/// The set of external identifiers we may resolve for an item. Every field is
/// nullable — we populate whatever a given provider or barcode gives us.
/// Corresponds to the <c>identifiers</c> object in the §3 data model.
/// </summary>
public sealed class MediaIdentifiers
{
    public string? Isbn13 { get; set; }
    public string? Isbn10 { get; set; }
    public string? Upc { get; set; }
    public string? Ean { get; set; }
    public string? TmdbId { get; set; }
    public string? ImdbId { get; set; }
    public string? TvmazeId { get; set; }
    public string? IgdbId { get; set; }
    public string? RawgId { get; set; }
    public string? ComicVineId { get; set; }

    /// <summary>True when no identifier field has been populated.</summary>
    public bool IsEmpty =>
        Isbn13 is null && Isbn10 is null && Upc is null && Ean is null &&
        TmdbId is null && ImdbId is null && TvmazeId is null &&
        IgdbId is null && RawgId is null && ComicVineId is null;
}
