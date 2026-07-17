using MediaLookup.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace MediaLookup.Infrastructure.Caching;

/// <summary>
/// Phase 0 cache skeleton backed by <see cref="IMemoryCache"/>. Phase 1+ can
/// swap in a distributed/MySQL-backed store behind the same interface without
/// touching callers.
/// </summary>
public sealed class InMemoryMediaCache : IMediaCache
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromHours(24);

    private readonly IMemoryCache _cache;

    public InMemoryMediaCache(IMemoryCache cache) => _cache = cache;

    public void Set(MediaItem item, TimeSpan? ttl = null)
    {
        var expiry = ttl ?? DefaultTtl;
        _cache.Set(IdKey(item.InternalId), item, expiry);
        foreach (var key in CacheKeys.IdentifierKeys(item.Identifiers))
        {
            _cache.Set(key, item, expiry);
        }
    }

    public void SetQuery(string queryKey, IReadOnlyList<MediaItem> items, TimeSpan? ttl = null)
    {
        _cache.Set(queryKey, items, ttl ?? DefaultTtl);
        foreach (var item in items)
        {
            Set(item, ttl);
        }
    }

    public bool TryGetById(Guid internalId, out MediaItem? item) =>
        _cache.TryGetValue(IdKey(internalId), out item);

    public bool TryGetByIdentifier(string identifierKey, out MediaItem? item) =>
        _cache.TryGetValue(identifierKey, out item);

    public bool TryGetQuery(string queryKey, out IReadOnlyList<MediaItem>? items) =>
        _cache.TryGetValue(queryKey, out items);

    private static string IdKey(Guid id) => $"item:{id:N}";
}
