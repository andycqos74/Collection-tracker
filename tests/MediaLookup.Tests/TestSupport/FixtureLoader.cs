using System.Text.Json;

namespace MediaLookup.Tests.TestSupport;

/// <summary>
/// Loads captured provider fixtures copied next to the test assembly. This is
/// the offline test harness from §8: normalisers are exercised against real
/// provider response shapes with no live keys and no network.
/// </summary>
public static class FixtureLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static string FixturesRoot =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures");

    /// <summary>Read the raw JSON text of a fixture file.</summary>
    public static string ReadText(string relativePath)
    {
        var path = Path.Combine(FixturesRoot, relativePath);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Fixture '{relativePath}' not found at '{path}'. Ensure it lives under tests/MediaLookup.Tests/Fixtures and is copied to output.",
                path);
        }

        return File.ReadAllText(path);
    }

    /// <summary>Read and deserialise a fixture into the given provider type.</summary>
    public static T Load<T>(string relativePath)
    {
        var json = ReadText(relativePath);
        return JsonSerializer.Deserialize<T>(json, Options)
            ?? throw new InvalidOperationException($"Fixture '{relativePath}' deserialised to null.");
    }
}
