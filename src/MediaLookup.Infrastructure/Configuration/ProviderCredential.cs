namespace MediaLookup.Infrastructure.Configuration;

/// <summary>
/// Credentials for a single external provider. Some providers need only an API
/// key; OAuth providers (IGDB via Twitch, eBay) also carry client id/secret.
/// Values are loaded from configuration/environment — never committed (see §8).
/// </summary>
public sealed class ProviderCredential
{
    /// <summary>Simple API key, when the provider uses one.</summary>
    public string? ApiKey { get; set; }

    /// <summary>OAuth client id (e.g. Twitch for IGDB, eBay).</summary>
    public string? ClientId { get; set; }

    /// <summary>OAuth client secret.</summary>
    public string? ClientSecret { get; set; }

    /// <summary>True when at least one credential value is present.</summary>
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey) ||
        (!string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret));
}
