namespace MediaLookup.Infrastructure.RateLimiting;

/// <summary>
/// A single provider's token bucket (see §8, rate limiting). Thread-safe.
/// Tokens refill continuously at <c>refillTokens / refillPeriod</c> up to
/// <c>capacity</c>. A <see cref="TimeProvider"/> is injected so tests can drive
/// time deterministically without real waits.
/// </summary>
public sealed class TokenBucketRateLimiter
{
    private readonly int _capacity;
    private readonly double _tokensPerSecond;
    private readonly TimeProvider _timeProvider;
    private readonly object _gate = new();

    private double _availableTokens;
    private long _lastRefillTimestamp;

    public TokenBucketRateLimiter(int capacity, int refillTokens, TimeSpan refillPeriod, TimeProvider? timeProvider = null)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        if (refillTokens <= 0) throw new ArgumentOutOfRangeException(nameof(refillTokens));
        if (refillPeriod <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(refillPeriod));

        _capacity = capacity;
        _tokensPerSecond = refillTokens / refillPeriod.TotalSeconds;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _availableTokens = capacity;
        _lastRefillTimestamp = _timeProvider.GetTimestamp();
    }

    /// <summary>Tokens currently available (after refilling for elapsed time).</summary>
    public double AvailableTokens
    {
        get
        {
            lock (_gate)
            {
                Refill();
                return _availableTokens;
            }
        }
    }

    /// <summary>
    /// Try to consume <paramref name="tokens"/> immediately. Returns true and
    /// consumes them when available; returns false without consuming otherwise.
    /// </summary>
    public bool TryAcquire(int tokens = 1)
    {
        if (tokens <= 0) throw new ArgumentOutOfRangeException(nameof(tokens));

        lock (_gate)
        {
            Refill();
            if (_availableTokens >= tokens)
            {
                _availableTokens -= tokens;
                return true;
            }

            return false;
        }
    }

    /// <summary>
    /// Wait until <paramref name="tokens"/> can be consumed, then consume them.
    /// Polls at short intervals; honours cancellation.
    /// </summary>
    public async Task AcquireAsync(int tokens = 1, CancellationToken cancellationToken = default)
    {
        if (tokens <= 0) throw new ArgumentOutOfRangeException(nameof(tokens));
        if (tokens > _capacity)
        {
            throw new ArgumentOutOfRangeException(nameof(tokens),
                $"Requested {tokens} tokens exceeds bucket capacity {_capacity}.");
        }

        while (!TryAcquire(tokens))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var waitFor = TimeToRefill(tokens);
            await Task.Delay(waitFor, _timeProvider, cancellationToken).ConfigureAwait(false);
        }
    }

    private TimeSpan TimeToRefill(int tokens)
    {
        lock (_gate)
        {
            Refill();
            var deficit = tokens - _availableTokens;
            if (deficit <= 0) return TimeSpan.Zero;
            var seconds = deficit / _tokensPerSecond;
            // Clamp to a small floor so we always yield.
            return TimeSpan.FromSeconds(Math.Max(seconds, 0.005));
        }
    }

    private void Refill()
    {
        var now = _timeProvider.GetTimestamp();
        var elapsed = _timeProvider.GetElapsedTime(_lastRefillTimestamp, now);
        if (elapsed <= TimeSpan.Zero) return;

        _availableTokens = Math.Min(_capacity, _availableTokens + elapsed.TotalSeconds * _tokensPerSecond);
        _lastRefillTimestamp = now;
    }
}
