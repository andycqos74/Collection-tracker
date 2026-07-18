using MediaLookup.Domain.Models;

namespace MediaLookup.Infrastructure.Caching;

/// <summary>
/// Caches normalised <see cref="MediaItem"/> records by internal id, by external
/// identifier (ISBN/UPC/provider-id) and by normalised query (see §8, Caching).
/// Only the normalised item + TTL is cached; the raw payload is not persisted.
/// </summary>
public interface IMediaCache
{
    /// <summary>Store an item, indexed by its internal id and any populated identifiers.</summary>
    void Set(MediaItem item, TimeSpan? ttl = null);

    /// <summary>Associate a normalised query key with a set of items.</summary>
    void SetQuery(string queryKey, IReadOnlyList<MediaItem> items, TimeSpan? ttl = null);

    /// <summary>Retrieve by internal id (backs <c>GET /api/item/{internalId}</c>).</summary>
    bool TryGetById(Guid internalId, out MediaItem? item);

    /// <summary>Retrieve by an external identifier key such as "isbn13:9780…".</summary>
    bool TryGetByIdentifier(string identifierKey, out MediaItem? item);

    /// <summary>Retrieve a previously cached query result set.</summary>
    bool TryGetQuery(string queryKey, out IReadOnlyList<MediaItem>? items);
}
