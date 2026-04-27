using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Server;

namespace KillStreak;

public static class StreakService
{
    public static int GetStreakTier(Entity e)
    {
        ITreeAttribute? tree = e.WatchedAttributes.GetTreeAttribute(KillStreakConstants.WatchedTreeKey);
        if (tree is not null && tree.HasAttribute("tier"))
        {
            return tree.GetInt("tier", 0);
        }

        return e.WatchedAttributes.GetInt(KillStreakConstants.WatchedTier, 0);
    }

    public static double GetStreakEndMs(Entity e)
    {
        ITreeAttribute? tree = e.WatchedAttributes.GetTreeAttribute(KillStreakConstants.WatchedTreeKey);
        if (tree is not null && tree.HasAttribute("streakEndMs"))
        {
            return tree.GetDouble("streakEndMs", 0);
        }

        return e.WatchedAttributes.GetDouble(KillStreakConstants.WatchedStreakEndMs, 0);
    }

    private static void SetStreakWatched(Entity e, int tier, double endMs, ICoreServerAPI? sapi = null)
    {
        ITreeAttribute k = e.WatchedAttributes.GetOrAddTreeAttribute(KillStreakConstants.WatchedTreeKey);
        k.SetInt("tier", tier);
        k.SetDouble("streakEndMs", endMs);
        // Bumps on every change so client sync reliably picks up timer refreshes (esp. at max tier).
        if (sapi is not null)
        {
            k.SetLong("streakEndSeq", sapi.World.ElapsedMilliseconds);
        }

        e.WatchedAttributes.SetInt(KillStreakConstants.WatchedTier, tier);
        e.WatchedAttributes.SetDouble(KillStreakConstants.WatchedStreakEndMs, endMs);
        e.WatchedAttributes.MarkPathDirty(KillStreakConstants.WatchedTreeKey);
    }

    public static void ApplyStatLayerForTier(Entity plr, int tier)
    {
        if (tier < 1)
        {
            ClearStatLayer(plr);
            return;
        }

        int t = Math.Min(tier, KillStreakConstants.MaxTier);
        float add = KillStreakConstants.PerTierAdd * t;
        foreach (string code in KillStreakConstants.LootStats)
        {
            plr.Stats.Set(code, KillStreakConstants.StatLayer, add, persistent: false);
        }

        float bloodlustMove = KillStreakConstants.BloodlustMoveSpeedBase
            + KillStreakConstants.BloodlustMoveSpeedPerTier * t;
        plr.Stats.Set("walkspeed", KillStreakConstants.StatLayer, bloodlustMove, persistent: false);
        plr.Stats.Set("sprintSpeed", KillStreakConstants.StatLayer, bloodlustMove, persistent: false);
    }

    public static void ClearStatLayer(Entity plr)
    {
        foreach (string code in KillStreakConstants.LootStats)
        {
            plr.Stats.Remove(code, KillStreakConstants.StatLayer);
        }

        plr.Stats.Remove("walkspeed", KillStreakConstants.StatLayer);
        plr.Stats.Remove("sprintSpeed", KillStreakConstants.StatLayer);
    }

    public static void GrantStreakForPlayer(IServerPlayer plr, ICoreServerAPI sapi)
    {
        Entity? e = plr.Entity;
        if (e is null)
        {
            return;
        }

        int cur = GetStreakTier(e);
        int next = Math.Min(KillStreakConstants.MaxTier, cur + 1);
        // Always extend from *current* server time at grant so each kill is a full StreakWindowMs
        // (death handlers can run slightly behind game time; flat keys are mirrored for sync).
        double now = sapi.World.ElapsedMilliseconds;
        double end = now + KillStreakConstants.StreakWindowMs;
        SetStreakWatched(e, next, end, sapi);

        ApplyStatLayerForTier(e, next);
    }

    public static void DecayIfExpired(IServerPlayer plr, ICoreServerAPI sapi, double whenMs)
    {
        Entity? e = plr.Entity;
        if (e is null)
        {
            return;
        }

        int t = GetStreakTier(e);
        if (t < 1)
        {
            return;
        }

        if (GetStreakEndMs(e) >= whenMs)
        {
            return;
        }

        SetStreakWatched(e, 0, 0, sapi);

        ClearStatLayer(e);
    }
}
