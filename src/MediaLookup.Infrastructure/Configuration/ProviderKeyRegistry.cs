using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MediaLookup.Infrastructure.Configuration;

/// <summary>
/// Central lookup for provider credentials. Provider integrations ask the
/// registry for their key set rather than reading configuration directly, so
/// secrets stay in one place and a missing key is reported consistently.
/// </summary>
public interface IProviderKeyRegistry
{
    /// <summary>Get the credentials for a provider, or null if the name is unknown.</summary>
    ProviderCredential? Get(string providerName);

    /// <summary>Get credentials, throwing if the provider is not configured.</summary>
    ProviderCredential Require(string providerName);

    /// <summary>True when the named provider has usable credentials.</summary>
    bool IsConfigured(string providerName);

    /// <summary>Provider names that currently have usable credentials.</summary>
    IReadOnlyCollection<string> ConfiguredProviders { get; }
}

/// <inheritdoc />
public sealed class ProviderKeyRegistry : IProviderKeyRegistry
{
    private readonly IReadOnlyDictionary<string, ProviderCredential> _credentials;

    public ProviderKeyRegistry(IOptions<ProviderKeyOptions> options, ILogger<ProviderKeyRegistry> logger)
    {
        _credentials = options.Value.AsMap();

        var configured = _credentials.Where(kv => kv.Value.IsConfigured).Select(kv => kv.Key).ToArray();
        logger.LogInformation(
            "Provider key registry initialised. Configured providers: {Configured}. Unconfigured: {Unconfigured}.",
            configured.Length == 0 ? "(none)" : string.Join(", ", configured),
            string.Join(", ", _credentials.Keys.Except(configured)));
    }

    public ProviderCredential? Get(string providerName) =>
        _credentials.TryGetValue(providerName, out var cred) ? cred : null;

    public ProviderCredential Require(string providerName)
    {
        var cred = Get(providerName);
        if (cred is null || !cred.IsConfigured)
        {
            throw new InvalidOperationException(
                $"Provider '{providerName}' is not configured. Set its credentials under the '{ProviderKeyOptions.SectionName}' configuration section.");
        }

        return cred;
    }

    public bool IsConfigured(string providerName) => Get(providerName)?.IsConfigured ?? false;

    public IReadOnlyCollection<string> ConfiguredProviders =>
        _credentials.Where(kv => kv.Value.IsConfigured).Select(kv => kv.Key).ToArray();
}
