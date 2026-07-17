namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// STAGE 1 (identify) for barcodes. Resolves scanned digits to a title +
/// identifiers + best-guess category. Implementations: ISBN direct-decode,
/// UPCitemdb, eBay Browse GTIN lookup (see §5a).
/// </summary>
public interface IBarcodeResolver
{
    /// <summary>Stable resolver key used in logs and result provenance.</summary>
    string Name { get; }

    /// <summary>Relative priority within the barcode cascade; lower runs first.</summary>
    int Priority { get; }

    /// <summary>
    /// True if this resolver can handle the given barcode (e.g. the ISBN
    /// resolver only accepts 978/979-prefixed EAN-13 or valid ISBN-10).
    /// </summary>
    bool CanResolve(string barcode);

    /// <summary>Resolve the barcode, or return null on a miss.</summary>
    Task<BarcodeResolution?> ResolveAsync(string barcode, CancellationToken cancellationToken = default);
}
