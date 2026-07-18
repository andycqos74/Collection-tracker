using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// STAGE 1 output for a barcode: a resolved title/identifier plus a best-guess
/// category, ready to route into the §5b enrich path.
/// </summary>
public sealed record BarcodeResolution
{
    /// <summary>The raw scanned digits this resolution came from.</summary>
    public required string Barcode { get; init; }

    /// <summary>Best-guess category, or null when the resolver could not classify it.</summary>
    public MediaCategory? Category { get; init; }

    /// <summary>A cleaned title string suitable for the enrich search.</summary>
    public required string Title { get; init; }

    public MediaIdentifiers Identifiers { get; init; } = new();

    /// <summary>0–1 confidence in the resolution.</summary>
    public double Confidence { get; init; }

    /// <summary>Which resolver produced this (e.g. "isbn", "upcitemdb").</summary>
    public required string Source { get; init; }
}
