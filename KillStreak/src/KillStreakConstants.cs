namespace KillStreak;

public static class KillStreakConstants
{
    public const string BehaviorPropertyName = "ksr-damage-target";

    public const int ParticipationWindowMs = 10_000;

    /// <summary>Time after each kill before the streak expires (70s: ~60s real play + headroom for late GUI sync).</summary>
    public const int StreakWindowMs = 70_000;
    public const int MaxTier = 10;
    public const float PerTierAdd = 0.2f;

    /// <summary>Bloodlust: +5% walk/sprint as soon as the streak is live (tier ≥ 1).</summary>
    public const float BloodlustMoveSpeedBase = 0.05f;

    /// <summary>Another +5% per tier, so the rush escalates with your tier.</summary>
    public const float BloodlustMoveSpeedPerTier = 0.05f;

    public const string StatLayer = "killstreak";

    /// <summary>Synced tree for client UI; flat keys below are read as fallback (older builds).</summary>
    public const string WatchedTreeKey = "ksr";

    public const string WatchedTier = "ksr_tier";
    public const string WatchedStreakEndMs = "ksr_streakEndMs";

    public static readonly string[] LootStats =
    [
        "animalLootDropRate",
        "forageDropRate",
        "wildCropDropRate",
        "vesselContentsDropRate",
        "rustyGearDropRate",
        "wholeVesselLootChance"
    ];
}
