namespace SpawnDev.RTC.Server;

/// <summary>Derived tracker classification for one peer's latest announce.</summary>
internal readonly record struct TrackerPeerState(bool IsSeeder, bool IsPartialSeed)
{
    public static TrackerPeerState FromAnnounce(string? announceEvent, long? left, TrackerPeerState? previous = null)
    {
        if (string.Equals(announceEvent, "paused", StringComparison.Ordinal))
            return new TrackerPeerState(false, true);
        if (string.Equals(announceEvent, "completed", StringComparison.Ordinal) || left == 0)
            return new TrackerPeerState(true, false);
        if (left is > 0)
            return new TrackerPeerState(false, false);
        return previous ?? new TrackerPeerState(false, false);
    }
}
