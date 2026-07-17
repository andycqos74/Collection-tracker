using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// A normalised text-search request (STAGE 2 enrich input). When
/// <see cref="Category"/> is null the router fans out across all categories.
/// </summary>
public sealed record MediaSearchQuery
{
    public required string Query { get; init; }

    public MediaCategory? Category { get; init; }

    /// <summary>Maximum number of candidates a provider should return.</summary>
    public int Limit { get; init; } = 10;
}
