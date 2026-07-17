namespace MediaLookup.Tests.TestSupport;

/// <summary>
/// A manually-advanced <see cref="TimeProvider"/> for deterministic time in
/// tests. Frequency is fixed to <see cref="TimeSpan.TicksPerSecond"/> so a
/// timestamp delta maps 1:1 onto elapsed ticks.
/// </summary>
public sealed class TestTimeProvider : TimeProvider
{
    private long _timestamp;
    private DateTimeOffset _utcNow = DateTimeOffset.UnixEpoch;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _timestamp;

    public override DateTimeOffset GetUtcNow() => _utcNow;

    /// <summary>Move the clock forward by the given amount.</summary>
    public void Advance(TimeSpan by)
    {
        if (by < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(by));
        _timestamp += by.Ticks;
        _utcNow += by;
    }
}
