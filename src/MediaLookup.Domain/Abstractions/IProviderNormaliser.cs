using MediaLookup.Domain.Models;

namespace MediaLookup.Domain.Abstractions;

/// <summary>
/// Maps a single provider's raw response shape onto the unified
/// <see cref="MediaItem"/> schema. Per §2 there is one normaliser per provider
/// response type, and each is unit-tested against a captured fixture so the
/// schema mapping is verified offline with no live keys (see §8, Testing).
/// </summary>
/// <typeparam name="TRaw">The provider's deserialised response type.</typeparam>
public interface IProviderNormaliser<in TRaw>
{
    /// <summary>The provider key written to <see cref="MediaItem.Source"/>.</summary>
    string Source { get; }

    /// <summary>Project a raw provider record onto a <see cref="MediaItem"/>.</summary>
    MediaItem Normalise(TRaw raw);
}
