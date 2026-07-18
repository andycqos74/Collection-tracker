using FluentAssertions;
using MediaLookup.Infrastructure.RateLimiting;
using MediaLookup.Tests.TestSupport;
using Xunit;

namespace MediaLookup.Tests;

/// <summary>
/// Verifies the token-bucket limiter deterministically using a fake clock —
/// no real waits, so it is CI-safe and fast.
/// </summary>
public sealed class RateLimiterTests
{
    [Fact]
    public void Bucket_starts_full_and_drains_on_acquire()
    {
        var time = new TestTimeProvider();
        var bucket = new TokenBucketRateLimiter(capacity: 3, refillTokens: 1, refillPeriod: TimeSpan.FromSeconds(1), time);

        bucket.TryAcquire().Should().BeTrue();
        bucket.TryAcquire().Should().BeTrue();
        bucket.TryAcquire().Should().BeTrue();
        bucket.TryAcquire().Should().BeFalse("the bucket is empty");
    }

    [Fact]
    public void Tokens_refill_over_time()
    {
        var time = new TestTimeProvider();
        var bucket = new TokenBucketRateLimiter(capacity: 2, refillTokens: 2, refillPeriod: TimeSpan.FromSeconds(1), time);

        bucket.TryAcquire(2).Should().BeTrue();
        bucket.TryAcquire().Should().BeFalse();

        // Advance half a period -> one token back (2 tokens/sec * 0.5s).
        time.Advance(TimeSpan.FromMilliseconds(500));
        bucket.TryAcquire().Should().BeTrue();
        bucket.TryAcquire().Should().BeFalse();
    }

    [Fact]
    public void Refill_never_exceeds_capacity()
    {
        var time = new TestTimeProvider();
        var bucket = new TokenBucketRateLimiter(capacity: 5, refillTokens: 100, refillPeriod: TimeSpan.FromSeconds(1), time);

        time.Advance(TimeSpan.FromHours(1));

        bucket.AvailableTokens.Should().BeApproximately(5, precision: 0.0001);
    }

    [Fact]
    public void Registry_returns_the_same_limiter_per_provider()
    {
        var registry = new RateLimiterRegistry(timeProvider: new TestTimeProvider());

        var first = registry.For("tmdb");
        var second = registry.For("tmdb");
        var other = registry.For("igdb");

        first.Should().BeSameAs(second);
        first.Should().NotBeSameAs(other);
    }
}
