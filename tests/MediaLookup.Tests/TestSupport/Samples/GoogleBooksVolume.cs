using System.Text.Json.Serialization;

namespace MediaLookup.Tests.TestSupport.Samples;

// Minimal Google Books "volume" shape — enough of the real response to exercise
// the normaliser harness. Phase 1 moves the production equivalent into the
// providers project; this sample lives in the test project as a worked example.

public sealed class GoogleBooksVolume
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("volumeInfo")]
    public GoogleBooksVolumeInfo? VolumeInfo { get; set; }
}

public sealed class GoogleBooksVolumeInfo
{
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public List<string>? Authors { get; set; }
    public string? Publisher { get; set; }
    public string? PublishedDate { get; set; }
    public string? Description { get; set; }
    public List<string>? Categories { get; set; }
    public List<GoogleBooksIndustryIdentifier>? IndustryIdentifiers { get; set; }
    public GoogleBooksImageLinks? ImageLinks { get; set; }
    public string? InfoLink { get; set; }
}

public sealed class GoogleBooksIndustryIdentifier
{
    public string? Type { get; set; }
    public string? Identifier { get; set; }
}

public sealed class GoogleBooksImageLinks
{
    public string? Thumbnail { get; set; }
}
