using System.Collections.Concurrent;

namespace MediaLookup.Infrastructure.RateLimiting;

/// <summary>Per-provider rate-limit configuration (see §4 notable limits).</summary>
public sealed record RateLimitPolicy(int Capacity, int RefillTokens, TimeSpan RefillPeriod)
{
    /// <summary>A generous default for providers with no documented hard limit.</summary>
    public static readonly RateLimitPolicy Default = new(Capacity: 20, RefillTokens: 20, RefillPeriod: TimeSpan.FromSeconds(1));
}

/// <summary>
/// Hands out one <see cref="TokenBucketRateLimiter"/> per provider, created lazily
/// from a policy. Provider integrations acquire before each outbound call.
/// </summary>
public interface IRateLimiterRegistry
{
    TokenBucketRateLimiter For(string providerName);
}

/// <inheritdoc />
public sealed class RateLimiterRegistry : IRateLimiterRegistry
{
    private readonly ConcurrentDictionary<string, TokenBucketRateLimiter> _limiters = new(StringComparer.OrdinalIgnoreCase);
    private readonly IReadOnlyDictionary<string, RateLimitPolicy> _policies;
    private readonly RateLimitPolicy _defaultPolicy;
    private readonly TimeProvider _timeProvider;

    public RateLimiterRegistry(
        IReadOnlyDictionary<string, RateLimitPolicy>? policies = null,
        RateLimitPolicy? defaultPolicy = null,
        TimeProvider? timeProvider = null)
    {
        _policies = policies ?? new Dictionary<string, RateLimitPolicy>(StringComparer.OrdinalIgnoreCase);
        _defaultPolicy = defaultPolicy ?? RateLimitPolicy.Default;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public TokenBucketRateLimiter For(string providerName) =>
        _limiters.GetOrAdd(providerName, name =>
        {
            var policy = _policies.TryGetValue(name, out var p) ? p : _defaultPolicy;
            return new TokenBucketRateLimiter(policy.Capacity, policy.RefillTokens, policy.RefillPeriod, _timeProvider);
        });
}
