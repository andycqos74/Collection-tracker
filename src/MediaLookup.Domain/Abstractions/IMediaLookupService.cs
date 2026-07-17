using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// The application-facing facade behind the §7 API contract. Controllers depend
/// only on this; it orchestrates the identify → enrich → normalise pipeline.
/// Phase 0 ships a stub implementation; Phase 1+ wires the real cascades.
/// </summary>
public interface IMediaLookupService
{
    /// <summary>Backs <c>GET /api/search</c>.</summary>
    Task<IReadOnlyList<MediaItem>> SearchAsync(MediaSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Backs <c>GET /api/lookup/barcode</c>. Results ranked by confidence.</summary>
    Task<IReadOnlyList<MediaItem>> LookupByBarcodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>Backs <c>POST /api/lookup/image</c>. Results ranked by confidence.</summary>
    Task<IReadOnlyList<MediaItem>> LookupByImageAsync(ImageIdentifyRequest request, CancellationToken cancellationToken = default);

    /// <summary>Backs <c>GET /api/item/{internalId}</c>. Returns null when not cached.</summary>
    Task<MediaItem?> GetItemAsync(Guid internalId, CancellationToken cancellationToken = default);
}
