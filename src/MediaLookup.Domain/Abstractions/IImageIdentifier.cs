namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// STAGE 1 (identify) for images. Turns a photo into a structured
/// identification that routes into the enrich path. Implementations: Anthropic
/// Vision LLM (primary), Ximilar (comics), Google Lens via SerpApi (see §5c).
/// </summary>
public interface IImageIdentifier
{
    /// <summary>Stable identifier key used in logs and result provenance.</summary>
    string Name { get; }

    /// <summary>Relative priority within the image cascade; lower runs first.</summary>
    int Priority { get; }

    /// <summary>Identify the image, or return null when nothing recognisable is found.</summary>
    Task<ImageIdentification?> IdentifyAsync(ImageIdentifyRequest request, CancellationToken cancellationToken = default);
}
