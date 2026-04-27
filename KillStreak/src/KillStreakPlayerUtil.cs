using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace KillStreak;

/// <summary>
/// Resolves <see cref="IServerPlayer"/> the same way in single-player, hosted, and dedicated servers.
/// </summary>
public static class KillStreakPlayerUtil
{
    public static IServerPlayer? AsServerPlayer(ICoreServerAPI sapi, EntityPlayer? attacker)
    {
        if (attacker is null)
        {
            return null;
        }

        if (attacker.Player is IServerPlayer sp1)
        {
            return sp1;
        }

        return GetServerPlayerByUid(sapi, attacker.PlayerUID);
    }

    /// <summary>
    /// Prefer <see cref="IWorldAccessor.PlayerByUid"/>; fall back to <see cref="IServerAPI.Players"/> so
    /// LAN / dedicated and edge cases where the world list is not yet in sync still resolve the killer.
    /// </summary>
    public static IServerPlayer? GetServerPlayerByUid(ICoreServerAPI sapi, string? playerUid)
    {
        if (string.IsNullOrEmpty(playerUid))
        {
            return null;
        }

        if (sapi.World.PlayerByUid(playerUid) is IServerPlayer w)
        {
            return w;
        }

        foreach (IPlayer pl in sapi.Server.Players)
        {
            if (pl?.PlayerUID == playerUid && pl is IServerPlayer sp)
            {
                return sp;
            }
        }

        return null;
    }
}
