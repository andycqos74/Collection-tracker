namespace MediaLookup.Domain.Models;

/// <summary>
/// A person or organisation credited on a <see cref="MediaItem"/>.
/// <paramref name="Role"/> is a free-form token such as author, director,
/// developer, writer, artist or studio — kept as a string so category-specific
/// roles can be added without a schema change.
/// </summary>
public sealed record Creator(string Role, string Name);
