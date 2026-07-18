namespace MediaLookup.Infrastructure.Configuration;

/// <summary>
/// Strongly-typed view over the <c>Providers</c> configuration section. Each
/// property maps to one entry in §10 (keys/accounts to provision). Bound from
/// configuration at startup; see <see cref="ProviderKeyRegistry"/> for lookups.
/// </summary>
public sealed class ProviderKeyOptions
{
    public const string SectionName = "Providers";

    public ProviderCredential GoogleBooks { get; set; } = new();
    public ProviderCredential OpenLibrary { get; set; } = new();
    public ProviderCredential IsbnDb { get; set; } = new();
    public ProviderCredential Tmdb { get; set; } = new();
    public ProviderCredential Omdb { get; set; } = new();
    public ProviderCredential Tvmaze { get; set; } = new();
    public ProviderCredential Igdb { get; set; } = new();
    public ProviderCredential Rawg { get; set; } = new();
    public ProviderCredential ComicVine { get; set; } = new();
    public ProviderCredential Metron { get; set; } = new();
    public ProviderCredential Marvel { get; set; } = new();
    public ProviderCredential UpcItemDb { get; set; } = new();
    public ProviderCredential Ebay { get; set; } = new();
    public ProviderCredential Anthropic { get; set; } = new();
    public ProviderCredential Ximilar { get; set; } = new();
    public ProviderCredential SerpApi { get; set; } = new();
    public ProviderCredential GoogleCloudVision { get; set; } = new();

    /// <summary>All credentials keyed by provider name, for the registry.</summary>
    public IReadOnlyDictionary<string, ProviderCredential> AsMap() => new Dictionary<string, ProviderCredential>(StringComparer.OrdinalIgnoreCase)
    {
        ["google-books"] = GoogleBooks,
        ["open-library"] = OpenLibrary,
        ["isbndb"] = IsbnDb,
        ["tmdb"] = Tmdb,
        ["omdb"] = Omdb,
        ["tvmaze"] = Tvmaze,
        ["igdb"] = Igdb,
        ["rawg"] = Rawg,
        ["comic-vine"] = ComicVine,
        ["metron"] = Metron,
        ["marvel"] = Marvel,
        ["upcitemdb"] = UpcItemDb,
        ["ebay"] = Ebay,
        ["anthropic"] = Anthropic,
        ["ximilar"] = Ximilar,
        ["serpapi"] = SerpApi,
        ["google-cloud-vision"] = GoogleCloudVision,
    };
}
