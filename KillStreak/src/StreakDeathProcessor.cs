using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Server;

namespace KillStreak;

/// <summary>
/// Kill credit is processed here, subscribed to <see cref="IEventAPI.OnEntityDeath"/>, not only in
/// <see cref="KillStreakTargetBehavior"/>. Engine order: <c>EntityBehaviorHealth</c> can call
/// <see cref="Entity.Die"/> from its <c>OnEntityReceiveDamage</c> while the outer
/// <see cref="Entity.ReceiveDamage"/> loop is still dispatching behaviors. <c>Die</c> invokes
/// <c>Api.Event.TriggerEntityDeath</c> <b>before</b> later behaviors (including our
/// <c>RegisterHit</c>) run, and before per-behavior <c>OnEntityDeath</c>. A solo killing blow
/// therefore often had no participation row yet, so co-op <see cref="HitParticipation"/> was empty
/// and the streak never incremented. The global event runs with the same <see cref="DamageSource"/>,
/// and we add a solo fallback when uids are empty but the death source is a valid streak hit.
/// </summary>
public static class StreakDeathProcessor
{
    public static void OnEntityDeathServer(ICoreServerAPI sapi, Entity victim, DamageSource? deathSrc)
    {
        if (sapi.World.Side != EnumAppSide.Server)
        {
            return;
        }

        if (victim is not (EntityPlayer or EntityAgent))
        {
            return;
        }

        long eid = victim.EntityId;
        double whenMs = sapi.World.ElapsedMilliseconds;

        var uids = HitParticipation.CollectValidParticipantsForKill(sapi.World, eid, whenMs);

        if (uids.Count == 0 && deathSrc is not null
            && DamageRules.IsStreakValidDamageSource(deathSrc, victim, out EntityPlayer? solo)
            && solo is not null
            && KillStreakPlayerUtil.AsServerPlayer(sapi, solo) is IServerPlayer)
        {
            uids.Add(solo.PlayerUID);
        }

        bool killIneligible = DamageRules.IsKillingBlowIneligibleForStreak(deathSrc);
        if (killIneligible && deathSrc is null && uids.Count > 0)
        {
            killIneligible = false;
        }

        if (killIneligible && deathSrc is { } d
            && DamageRules.WaiveIneligibleKillingBlowStreak(d, uids.Count > 0))
        {
            killIneligible = false;
        }

        if (killIneligible)
        {
            HitParticipation.RemoveEntity(eid);
            return;
        }

        HitParticipation.RemoveEntity(eid);

        if (!TargetRules.IsStreakViableTarget(victim, null))
        {
            return;
        }

        foreach (string uid in uids)
        {
            if (KillStreakPlayerUtil.GetServerPlayerByUid(sapi, uid) is not { } sp)
            {
                continue;
            }

            if (sp.Entity is null)
            {
                continue;
            }

            StreakService.GrantStreakForPlayer(sp, sapi);
        }
    }
}
