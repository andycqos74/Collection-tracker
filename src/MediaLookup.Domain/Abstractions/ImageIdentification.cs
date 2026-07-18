using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// A single image-identify request: the raw bytes plus optional hints.
/// </summary>
public sealed record ImageIdentifyRequest
{
    public required byte[] ImageBytes { get; init; }

    /// <summary>MIME type of <see cref="ImageBytes"/> (e.g. "image/jpeg").</summary>
    public required string ContentType { get; init; }

    /// <summary>
    /// Optional user-supplied category hint. When set to Comic the pipeline may
    /// route to the collectibles recogniser (see §5c).
    /// </summary>
    public MediaCategory? CategoryHint { get; init; }
}

/// <summary>
/// STAGE 1 output for an image: the clean structured object the enrich path
/// expects. The Vision-LLM step doubles as the normaliser for image input.
/// </summary>
public sealed record ImageIdentification
{
    public MediaCategory? Category { get; init; }

    public required string Title { get; init; }

    public IReadOnlyList<Creator> Creators { get; init; } = Array.Empty<Creator>();

    public int? Year { get; init; }

    public MediaIdentifiers Identifiers { get; init; } = new();

    /// <summary>0–1 model-reported confidence.</summary>
    public double Confidence { get; init; }

    /// <summary>Which identifier produced this (e.g. "anthropic-vision", "ximilar").</summary>
    public required string Source { get; init; }
}
