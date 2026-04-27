using System.Collections.Concurrent;
using Vintagestory.API.Common;

namespace KillStreak;

public static class HitParticipation
{
    private static readonly ConcurrentDictionary<long, ConcurrentDictionary<string, double>> s_lastHitMsByEntity = new();

    public static void RegisterHit(IWorldAccessor w, long victimEid, string playerUid, double whenMs)
    {
        if (w.Side != EnumAppSide.Server)
        {
            return;
        }

        var dict = s_lastHitMsByEntity.GetOrAdd(victimEid, _ => new ConcurrentDictionary<string, double>(StringComparer.Ordinal));
        dict[playerUid] = whenMs;
        double cutoff = whenMs - KillStreakConstants.ParticipationWindowMs;
        foreach (string k in dict.Keys)
        {
            if (dict.TryGetValue(k, out double t) && t < cutoff)
            {
                dict.TryRemove(k, out _);
            }
        }
    }

    public static List<string> CollectValidParticipantsForKill(IWorldAccessor w, long victimEid, double whenMs)
    {
        if (!s_lastHitMsByEntity.TryGetValue(victimEid, out ConcurrentDictionary<string, double>? dict) || dict is null)
        {
            return new List<string>();
        }

        var list = new List<string>(8);
        double cutoff = whenMs - KillStreakConstants.ParticipationWindowMs;
        foreach (KeyValuePair<string, double> p in dict)
        {
            if (p.Value >= cutoff)
            {
                list.Add(p.Key);
            }
        }

        return list;
    }

    public static void RemoveEntity(long eid) => s_lastHitMsByEntity.TryRemove(eid, out _);
}
