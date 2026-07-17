using MediaLookup.Domain.Abstractions;
using MediaLookup.Domain.Models;
using MediaLookup.Infrastructure.Caching;
using Microsoft.Extensions.Logging;

namespace MediaLookup.Infrastructure.Services;

/// <summary>
/// Phase 0 stub. Implements the §7 contract with deterministic placeholder
/// <see cref="MediaItem"/>s so the endpoints, caching and DI graph can be
/// exercised end-to-end with no live provider keys. Phase 1+ replaces this with
/// the real identify → enrich → normalise pipeline behind the same interface.
/// </summary>
public sealed class StubMediaLookupService : IMediaLookupService
{
    private const string SourceName = "stub";

    private readonly IMediaCache _cache;
    private readonly ILogger<StubMediaLookupService> _logger;

    public StubMediaLookupService(IMediaCache cache, ILogger<StubMediaLookupService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public Task<IReadOnlyList<MediaItem>> SearchAsync(MediaSearchQuery query, CancellationToken cancellationToken = default)
    {
        var queryKey = CacheKeys.ForQuery(query);
        if (_cache.TryGetQuery(queryKey, out var cached) && cached is not null)
        {
            _logger.LogDebug("Cache hit for query {QueryKey}", queryKey);
            return Task.FromResult(cached);
        }

        var categories = query.Category is { } c ? new[] { c } : AllCategories;
        var items = categories
            .Select(category => BuildStub(category, $"{query.Query} ({category})", confidence: 1.0))
            .ToList();

        _cache.SetQuery(queryKey, items);
        _logger.LogInformation("Stub search served {Count} item(s) for '{Query}' via {Source}", items.Count, query.Query, SourceName);
        return Task.FromResult<IReadOnlyList<MediaItem>>(items);
    }

    public Task<IReadOnlyList<MediaItem>> LookupByBarcodeAsync(string code, CancellationToken cancellationToken = default)
    {
        // Stub heuristic mirroring §5a: 978/979 EAN-13 prefixes are books.
        var looksLikeIsbn = code.Length == 13 && (code.StartsWith("978") || code.StartsWith("979"));
        var category = looksLikeIsbn ? MediaCategory.Book : MediaCategory.Film;

        var item = BuildStub(category, $"Barcode {code}", confidence: looksLikeIsbn ? 0.99 : 0.5);
        if (looksLikeIsbn)
        {
            item.Identifiers.Isbn13 = code;
        }
        else
        {
            item.Identifiers.Upc = code;
        }

        _cache.Set(item);
        return Task.FromResult<IReadOnlyList<MediaItem>>(new[] { item });
    }

    public Task<IReadOnlyList<MediaItem>> LookupByImageAsync(ImageIdentifyRequest request, CancellationToken cancellationToken = default)
    {
        var category = request.CategoryHint ?? MediaCategory.Book;
        var item = BuildStub(category, "Identified from image", confidence: 0.6);
        _cache.Set(item);
        return Task.FromResult<IReadOnlyList<MediaItem>>(new[] { item });
    }

    public Task<MediaItem?> GetItemAsync(Guid internalId, CancellationToken cancellationToken = default)
    {
        _cache.TryGetById(internalId, out var item);
        return Task.FromResult(item);
    }

    private static readonly MediaCategory[] AllCategories =
        Enum.GetValues<MediaCategory>();

    private static MediaItem BuildStub(MediaCategory category, string title, double confidence) => new()
    {
        Category = category,
        Title = title,
        SortTitle = title.ToLowerInvariant(),
        Creators = new List<Creator> { new("author", "Stub Creator") },
        Description = "Placeholder record produced by the Phase 0 stub service.",
        Source = SourceName,
        Confidence = confidence,
    };
}
