using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Server;

namespace KillStreak;

public sealed class KillStreakTargetBehavior : EntityBehavior
{
    public KillStreakTargetBehavior(Entity entity)
        : base(entity)
    {
    }

    public override string PropertyName() => KillStreakConstants.BehaviorPropertyName;

    public override void Initialize(EntityProperties properties, JsonObject? typeAttributes)
    {
    }

    public override void OnEntityReceiveDamage(DamageSource damageSource, ref float damage)
    {
        if (entity is null)
        {
            return;
        }

        if (entity.Api.Side != EnumAppSide.Server)
        {
            return;
        }

        if (entity.Api is not ICoreServerAPI sapi)
        {
            return;
        }

        Entity victim = entity;

        if (!DamageRules.IsStreakValidDamageSource(damageSource, victim, out EntityPlayer? attacker))
        {
            return;
        }

        if (!TargetRules.IsStreakViableTarget(victim, attacker))
        {
            return;
        }

        if (KillStreakPlayerUtil.AsServerPlayer(sapi, attacker) is not IServerPlayer sp)
        {
            return;
        }

        double ms = sapi.World.ElapsedMilliseconds;
        HitParticipation.RegisterHit(sapi.World, victim.EntityId, sp.PlayerUID, ms);
    }

    public override void OnEntityDespawn(EntityDespawnData despawn)
    {
        if (despawn.Reason != EnumDespawnReason.Death && entity is { })
        {
            HitParticipation.RemoveEntity(entity.EntityId);
        }
    }
}
