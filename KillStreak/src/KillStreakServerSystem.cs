using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Server;

namespace KillStreak;

public class KillStreakServerSystem : ModSystem
{
    private ICoreServerAPI? sapi;
    private long tickId;

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

    public override void StartServerSide(ICoreServerAPI api)
    {
        sapi = api;
        api.RegisterEntityBehaviorClass(KillStreakConstants.BehaviorPropertyName, typeof(KillStreakTargetBehavior));
        api.Event.OnEntityLoaded += OnEntityLoaded;
        api.Event.OnEntityDeath += OnEntityDeath;
        tickId = api.Event.RegisterGameTickListener(OnStreakTimer, 1000, 0);
    }

    public override void Dispose()
    {
        if (sapi is not null)
        {
            sapi.Event.OnEntityLoaded -= OnEntityLoaded;
            sapi.Event.OnEntityDeath -= OnEntityDeath;
            sapi.Event.UnregisterGameTickListener(tickId);
        }

        sapi = null;
    }

    private void OnEntityDeath(Entity entity, DamageSource? damageSource)
    {
        if (sapi is null)
        {
            return;
        }

        StreakDeathProcessor.OnEntityDeathServer(sapi, entity, damageSource);
    }

    private void OnEntityLoaded(Entity e)
    {
        if (sapi is null || e is not EntityAgent)
        {
            return;
        }

        if (e.HasBehavior(KillStreakConstants.BehaviorPropertyName))
        {
            return;
        }

        e.AddBehavior(new KillStreakTargetBehavior(e));
    }

    private void OnStreakTimer(float dt)
    {
        if (sapi is null)
        {
            return;
        }

        double ms = sapi.World.ElapsedMilliseconds;
        foreach (IPlayer? plr in sapi.Server.Players)
        {
            if (plr is not IServerPlayer p)
            {
                continue;
            }

            if (p.Entity is null)
            {
                continue;
            }

            StreakService.DecayIfExpired(p, sapi, ms);
        }
    }
}
