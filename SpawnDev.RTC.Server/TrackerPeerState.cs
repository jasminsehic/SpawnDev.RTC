namespace SpawnDev.RTC.Server;

/// <summary>BEP 21 status of one peer in one torrent room.</summary>
public readonly record struct TrackerPeerState(bool IsSeeder, bool IsPartialSeed)
{
    public static TrackerPeerState FromAnnounce(string? announceEvent, long? left, TrackerPeerState previous = default)
    {
        if (announceEvent == "paused") return new(false, true);
        if (left == 0 || (left is null && announceEvent == "completed")) return new(true, false);
        if (left > 0) return new(false, false);
        return new(previous.IsSeeder, false);
    }
}
