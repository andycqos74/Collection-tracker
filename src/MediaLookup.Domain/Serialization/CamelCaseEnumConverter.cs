using System.Text.Json;
using System.Text.Json.Serialization;

namespace MediaLookup.Domain.Serialization;

/// <summary>
/// Serialises enum members as camelCase strings. For the single-word members
/// used in this domain (Book, Film, Tv, ...) camelCase collapses to the
/// lowercase tokens the §7 API contract expects ("book", "film", "tv").
/// </summary>
public sealed class CamelCaseEnumConverter : JsonStringEnumConverter
{
    public CamelCaseEnumConverter()
        : base(JsonNamingPolicy.CamelCase, allowIntegerValues: false)
    {
    }
}
