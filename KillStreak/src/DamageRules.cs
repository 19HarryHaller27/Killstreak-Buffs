using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace KillStreak;

public static class DamageRules
{
    public static bool IsStreakValidDamageSource(DamageSource? src, Entity? victim, out EntityPlayer? attacker)
    {
        attacker = null;
        if (src is null || victim is null)
        {
            return false;
        }

        if (IsBadDamageSourceContainer(src))
        {
            return false;
        }

        if (IsBadElementalOrDotTypeForParticipation(src))
        {
            return false;
        }

        if (!TryGetStreakAttackingPlayer(src, out attacker) || attacker is null)
        {
            return false;
        }

        if (attacker.EntityId == victim.EntityId)
        {
            attacker = null;
            return false;
        }

        if (!IsStreakWeaponLikeDamage(src))
        {
            return false;
        }

        return true;
    }

    public static bool IsKillingBlowIneligibleForStreak(DamageSource? deathSrc)
    {
        if (deathSrc is null)
        {
            return true;
        }

        if (deathSrc.Type is EnumDamageType.Fire or EnumDamageType.Heat)
        {
            return true;
        }

        if (IsBadDamageSourceContainer(deathSrc))
        {
            return true;
        }

        if (IsBadElementalOrDotTypeForParticipation(deathSrc))
        {
            return true;
        }

        return !IsStreakWeaponLikeDamage(deathSrc);
    }

    /// <summary>
    /// If <see cref="IsKillingBlowIneligibleForStreak"/> is true (e.g. Block source, suffocation type, or
    /// non-weapon), we can still count the kill when a player had a valid weapon hit in the co-op
    /// window and the last damage is typical "pit/crowd" (suffocation, gravity) or a pit fall, but
    /// never for fire/heat kills.
    /// </summary>
    public static bool WaiveIneligibleKillingBlowStreak(DamageSource deathSrc, bool hasWeaponParticipation)
    {
        if (!hasWeaponParticipation)
        {
            return false;
        }

        if (deathSrc.Type is EnumDamageType.Fire or EnumDamageType.Heat)
        {
            return false;
        }

        if (deathSrc.Source == EnumDamageSource.Fall)
        {
            return true;
        }

        return deathSrc.Type
            is EnumDamageType.Suffocation
            or EnumDamageType.Gravity;
    }

    /// <summary>
    /// <see cref="DamageSource.GetCauseEntity"/> is <c>CauseEntity ?? SourceEntity</c>. For melee,
    /// <see cref="DamageSource.SourceEntity"/> is usually the player. For arrows/throwns,
    /// <c>GetCauseEntity()</c> is often the projectile — resolve the actual player via
    /// <see cref="IProjectile.FiredBy"/>.
    /// </summary>
    public static bool TryGetStreakAttackingPlayer(DamageSource src, out EntityPlayer? attacker)
    {
        attacker = null;
        Entity? c = src.GetCauseEntity();
        if (c is EntityPlayer p0)
        {
            attacker = p0;
            return true;
        }

        if (c is IProjectile cProj)
        {
            if (cProj.FiredBy is EntityPlayer fromCauseProj)
            {
                attacker = fromCauseProj;
                return true;
            }
        }

        if (src.SourceEntity is IProjectile sProj)
        {
            if (sProj.FiredBy is EntityPlayer fromSourceProj)
            {
                attacker = fromSourceProj;
                return true;
            }
        }

        if (src.SourceEntity is EntityPlayer p3)
        {
            attacker = p3;
            return true;
        }

        return false;
    }

    private static bool IsBadElementalOrDotTypeForParticipation(DamageSource src)
    {
        return src.Type
            is EnumDamageType.Gravity
            or EnumDamageType.Suffocation
            or EnumDamageType.Poison
            or EnumDamageType.Frost
            or EnumDamageType.Electricity
            or EnumDamageType.Acid
            or EnumDamageType.Heal
            or EnumDamageType.Hunger;
    }

    /// <summary>
    /// Sources that never count for streak, regardless of damage type. Do <b>not</b> include
    /// <see cref="EnumDamageSource.Internal"/> or <see cref="EnumDamageSource.Unknown"/> here: 1.22+ can
    /// attribute player weapon and projectile hits to those (then we still gate via attacker + weapon type).
    /// </summary>
    private static bool IsBadDamageSourceContainer(DamageSource src)
    {
        return src.Source
            is EnumDamageSource.Block
            or EnumDamageSource.Explosion
            or EnumDamageSource.Fall
            or EnumDamageSource.Drown
            or EnumDamageSource.Bleed
            or EnumDamageSource.Void
            or EnumDamageSource.Suicide
            or EnumDamageSource.Revive
            or EnumDamageSource.Weather;
    }

    private static bool IsNarrowWeaponDamageType(DamageSource src)
    {
        return src.Type
            is EnumDamageType.BluntAttack
            or EnumDamageType.SlashingAttack
            or EnumDamageType.PiercingAttack
            or EnumDamageType.Crushing
            or EnumDamageType.Injury;
    }

    /// <summary>
    /// Includes known melee/bow/weapon enum types, plus any direct <see cref="EnumDamageSource.Player"/>
    /// or <see cref="EnumDamageSource.Entity"/> hit that is not fire/DoT, so 1.22+ attack tags still
    /// count for streak when the game adds new <see cref="EnumDamageType"/> values.
    /// </summary>
    public static bool IsStreakWeaponLikeDamage(DamageSource src)
    {
        if (IsNarrowWeaponDamageType(src))
        {
            return true;
        }

        // 1.22+ often sets CauseEntity for melee, but Source may be Internal/Unknown (see API notes on
        // DamageSource.CauseEntity). If we can identify a player as the instigator, count it like a
        // weapon hit as long as the type is not fire, heat, or the elemental/DoT block list.
        if (src.GetCauseEntity() is EntityPlayer)
        {
            if (src.Type is EnumDamageType.Fire or EnumDamageType.Heat)
            {
                return false;
            }

            if (IsBadElementalOrDotTypeForParticipation(src))
            {
                return false;
            }

            return true;
        }

        if (src.Source is EnumDamageSource.Player or EnumDamageSource.Entity)
        {
            if (src.Type is EnumDamageType.Fire or EnumDamageType.Heat)
            {
                return false;
            }

            if (IsBadElementalOrDotTypeForParticipation(src))
            {
                return false;
            }

            return true;
        }

        return false;
    }
}
