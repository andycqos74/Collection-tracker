using System.Text.Json.Serialization;
using MediaLookup.Domain.Serialization;

namespace MediaLookup.Domain.Models;

/// <summary>
/// The five media categories supported in v1. Serialised as the lowercase
/// string tokens used across the §7 API contract ("book", "film", ...).
/// </summary>
[JsonConverter(typeof(CamelCaseEnumConverter))]
public enum MediaCategory
{
    Book,
    Film,
    Tv,
    Game,
    Comic
}
