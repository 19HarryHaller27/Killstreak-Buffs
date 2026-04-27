using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace KillStreak;

public static class TargetRules
{
    public static bool IsStreakViableTarget(Entity? e, Entity? playerAttacker)
    {
        if (e is null)
        {
            return false;
        }

        if (e is not (EntityPlayer or EntityAgent))
        {
            return false;
        }

        if (playerAttacker is not null && e.EntityId == playerAttacker.EntityId)
        {
            return false;
        }

        if (e.Properties?.Attributes?["tamed"]?.AsBool() == true)
        {
            return false;
        }

        string? path = e.Code?.Path;
        if (path is not null
            && (path.Contains("tamed", StringComparison.OrdinalIgnoreCase) || path.Contains("semitamed", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (e.HasBehavior("tameable") && e.WatchedAttributes.GetTreeAttribute("nametagData") is not null)
        {
            return false;
        }

        return true;
    }
}
