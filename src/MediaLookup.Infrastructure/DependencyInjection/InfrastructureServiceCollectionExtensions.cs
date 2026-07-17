using MediaLookup.Domain.Abstractions;
using MediaLookup.Infrastructure.Caching;
using MediaLookup.Infrastructure.Configuration;
using MediaLookup.Infrastructure.RateLimiting;
using MediaLookup.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediaLookup.Infrastructure.DependencyInjection;

/// <summary>
/// Wires the Phase 0 infrastructure: config/secrets registry, cache skeleton,
/// per-provider rate limiters and the stub lookup service.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddMediaLookupInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Config / secrets loader + provider key registry.
        services.Configure<ProviderKeyOptions>(configuration.GetSection(ProviderKeyOptions.SectionName));
        services.AddSingleton<IProviderKeyRegistry, ProviderKeyRegistry>();

        // Clock (injectable for deterministic tests).
        services.AddSingleton(TimeProvider.System);

        // Cache layer skeleton.
        services.AddMemoryCache();
        services.AddSingleton<IMediaCache, InMemoryMediaCache>();

        // Per-provider token-bucket rate limiters, seeded with §4 limits.
        services.AddSingleton<IRateLimiterRegistry>(sp =>
            new RateLimiterRegistry(DefaultRateLimitPolicies, timeProvider: sp.GetRequiredService<TimeProvider>()));

        // Phase 0 stub implementation of the §7 contract.
        services.AddSingleton<IMediaLookupService, StubMediaLookupService>();

        return services;
    }

    /// <summary>
    /// Starting rate-limit policies drawn from the §4 provider map. Conservative
    /// where a provider documents a hard limit; the registry default covers the rest.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, RateLimitPolicy> DefaultRateLimitPolicies =
        new Dictionary<string, RateLimitPolicy>(StringComparer.OrdinalIgnoreCase)
        {
            ["tmdb"] = new(Capacity: 40, RefillTokens: 40, RefillPeriod: TimeSpan.FromSeconds(10)),
            ["omdb"] = new(Capacity: 1, RefillTokens: 1000, RefillPeriod: TimeSpan.FromDays(1)),
            ["igdb"] = new(Capacity: 4, RefillTokens: 4, RefillPeriod: TimeSpan.FromSeconds(1)),
            ["isbndb"] = new(Capacity: 1, RefillTokens: 1, RefillPeriod: TimeSpan.FromSeconds(1)),
            ["upcitemdb"] = new(Capacity: 1, RefillTokens: 100, RefillPeriod: TimeSpan.FromDays(1)),
            ["serpapi"] = new(Capacity: 1, RefillTokens: 100, RefillPeriod: TimeSpan.FromDays(30)),
        };
}
