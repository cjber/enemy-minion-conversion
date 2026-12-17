using System;
using System.Collections.Generic;

namespace EnemyMinions.Common;

public enum ConvertFailure
{
    None,
    NoTarget,
    NotHostile,
    Boss,
    Invulnerable,
    OutOfRange,
    MinionCap,
}

public enum CharmTier
{
    Basic = 0,
    Greater = 1,
    Master = 2,
}

public enum RangedStyle
{
    None = 0,
    Arrow = 1,
    Gun = 2,
    Magic = 3,
    Fire = 4,
    Sting = 5,
    Bone = 6,
}

public readonly record struct TargetSnapshot(
    bool Active,
    bool Friendly,
    bool TownNPC,
    bool Boss,
    bool Invulnerable,
    bool DontTakeDamage,
    bool IsCritter,
    float Distance);

public readonly record struct EnemySnapshot(
    int LifeMax,
    int Damage,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height,
    bool Flying,
    RangedStyle Ranged);

public readonly record struct MinionStats(
    int Damage,
    int MaxLife,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height,
    bool Flying,
    RangedStyle Ranged);

public readonly record struct TargetChoice(int Index, ConvertFailure Failure);

public readonly record struct Vec2(float X, float Y)
{
    public static Vec2 Zero => new(0f, 0f);

    public float Length => MathF.Sqrt(X * X + Y * Y);

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 a, float scale) => new(a.X * scale, a.Y * scale);
}

public readonly record struct MinionRecord(
    string OwnerName,
    int SourceType,
    bool Flying,
    RangedStyle Ranged,
    float X,
    float Y,
    int Damage,
    int Life,
    int LifeMax,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height);

/// <summary>
/// Pure rules for charming ordinary enemies into minions and directing them in combat.
/// This file has no Terraria types so tests can run without tModLoader.
/// </summary>
public static class ConversionRules
{
    public const int TilePixels = 16;

    public const int DefaultMaxMinions = 3;
    public const int MinMaxMinions = 1;
    public const int MaxMaxMinions = 9;
    public const int MaxEffectiveMinions = 12;

    public const int DefaultRangeTiles = 45;
    public const int MinRangeTiles = 10;
    public const int MaxRangeTiles = 100;

    public const int DefaultDamagePercent = 60;
    public const int MinDamagePercent = 25;
    public const int MaxDamagePercent = 200;
    public const int DefaultHealthPercent = 80;
    public const int MinHealthPercent = 25;
    public const int MaxHealthPercent = 200;

    public const int DefaultAggroRangeTiles = 40;
    public const int MinAggroRangeTiles = 5;
    public const int MaxAggroRangeTiles = 120;

    public const int GreaterSlotBonus = 1;
    public const int MasterSlotBonus = 3;
    public const int GreaterStatBonusPercent = 20;
    public const int MasterStatBonusPercent = 50;
    public const int GreaterRangePercent = 120;
    public const int MasterRangePercent = 150;
    public const int MasterCharmCount = 3;

    public const int MinDamage = 1;
    public const int MaxDamage = 120;
    public const int MinLife = 20;
    public const int MaxLife = 600;
    public const int MaxDefense = 50;
    public const int MinBodySize = 16;
    public const int MaxBodyWidth = 160;
    public const int MaxBodyHeight = 200;

    public const int AttackCooldownTicks = 24;
    public const float GiveUpRangePixels = 1400f;
    public const float StandOffPadding = 10f;
    public const float RangedStandOffPadding = 120f;
    public const float FollowDistancePixels = 56f;
    public const float TeleportDistancePixels = 1000f;
    public const float ProjectileSpeed = 8.5f;

    public const float GroundMoveSpeed = 5.0f;
    public const float GroundAcceleration = 0.3f;
    public const float FlyingMoveSpeed = 6.0f;
    public const float FlyingAcceleration = 0.35f;
    public const float GravityPerTick = 0.4f;
    public const float MaxFallSpeed = 12f;
    public const float JumpVelocity = -7.5f;

    public static int NormalizeMaxMinions(int value) => Math.Clamp(value, MinMaxMinions, MaxMaxMinions);

    public static int NormalizeRangeTiles(int value) => Math.Clamp(value, MinRangeTiles, MaxRangeTiles);

    public static float RangePixels(int tiles) => NormalizeRangeTiles(tiles) * TilePixels;

    public static int NormalizeDamagePercent(int value) => Math.Clamp(value, MinDamagePercent, MaxDamagePercent);

    public static int NormalizeHealthPercent(int value) => Math.Clamp(value, MinHealthPercent, MaxHealthPercent);

    public static int NormalizeAggroRangeTiles(int value) => Math.Clamp(value, MinAggroRangeTiles, MaxAggroRangeTiles);

    public static float AggroRangePixels(int tiles) => NormalizeAggroRangeTiles(tiles) * TilePixels;

    public static CharmTier NormalizeTier(int tier) => (CharmTier)Math.Clamp(tier, (int)CharmTier.Basic, (int)CharmTier.Master);

    public static int TierSlotBonus(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterSlotBonus,
        CharmTier.Master => MasterSlotBonus,
        _ => 0,
    };

    public static int TierStatBonusPercent(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterStatBonusPercent,
        CharmTier.Master => MasterStatBonusPercent,
        _ => 0,
    };

    public static int TierRangePercent(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterRangePercent,
        CharmTier.Master => MasterRangePercent,
        _ => 100,
    };

    public static int EffectiveMaxMinions(int maxMinions, CharmTier tier) =>
        Math.Min(MaxEffectiveMinions, NormalizeMaxMinions(maxMinions) + TierSlotBonus(tier));

    public static int EffectiveDamagePercent(int damagePercent, CharmTier tier) =>
        NormalizeDamagePercent(damagePercent + TierStatBonusPercent(tier));

    public static int EffectiveHealthPercent(int healthPercent, CharmTier tier) =>
        NormalizeHealthPercent(healthPercent + TierStatBonusPercent(tier));

    public static float EffectiveRangePixels(int rangeTiles, CharmTier tier) =>
        RangePixels(rangeTiles) * TierRangePercent(tier) / 100f;

    public static int EffectiveRangeTiles(int rangeTiles, CharmTier tier) =>
        RoundAway(NormalizeRangeTiles(rangeTiles) * TierRangePercent(tier) / 100f);

    public static int CharmCount(CharmTier tier) => tier == CharmTier.Master ? MasterCharmCount : 1;

    public static bool IsAttackable(TargetSnapshot target) =>
        target.Active
        && !target.Friendly
        && !target.TownNPC
        && !target.IsCritter
        && !target.Invulnerable
        && !target.DontTakeDamage;

    public static ConvertFailure ValidateTarget(TargetSnapshot target, int currentMinions, int maxMinions, float rangePixels)
    {
        if (!target.Active)
            return ConvertFailure.NoTarget;
        if (target.Friendly || target.TownNPC || target.IsCritter)
            return ConvertFailure.NotHostile;
        if (target.Boss)
            return ConvertFailure.Boss;
        if (target.Invulnerable || target.DontTakeDamage)
            return ConvertFailure.Invulnerable;
        float range = Math.Max(0f, rangePixels);
        if (target.Distance < 0f || target.Distance > range)
            return ConvertFailure.OutOfRange;
        int cap = Math.Clamp(maxMinions, MinMaxMinions, MaxEffectiveMinions);
        if (currentMinions >= cap)
            return ConvertFailure.MinionCap;
        return ConvertFailure.None;
    }

    /// <summary>
    /// Picks the nearest enemy that can be charmed. If none can be charmed, reports the
    /// failure of the nearest hostile in range so the player gets a useful message.
    /// </summary>
    public static TargetChoice ChooseConvertTarget(IReadOnlyList<TargetSnapshot> targets, int currentMinions, int maxMinions, float rangePixels)
    {
        if (targets == null)
            return new TargetChoice(-1, ConvertFailure.NoTarget);

        int best = -1;
        float bestDistance = float.MaxValue;
        ConvertFailure nearestFailure = ConvertFailure.NoTarget;
        float nearestFailureDistance = float.MaxValue;

        for (int i = 0; i < targets.Count; i++)
        {
            TargetSnapshot target = targets[i];
            if (!target.Active)
                continue;

            ConvertFailure failure = ValidateTarget(target, currentMinions, maxMinions, rangePixels);
            if (failure == ConvertFailure.None)
            {
                if (target.Distance < bestDistance)
                {
                    best = i;
                    bestDistance = target.Distance;
                }
            }
            else if (failure != ConvertFailure.NoTarget && target.Distance < nearestFailureDistance)
            {
                nearestFailure = failure;
                nearestFailureDistance = target.Distance;
            }
        }

        return best >= 0 ? new TargetChoice(best, ConvertFailure.None) : new TargetChoice(-1, nearestFailure);
    }

    public static int PickAttackTarget(IReadOnlyList<TargetSnapshot> targets, float aggroRange, bool attackBosses = true)
    {
        if (targets == null)
            return -1;
        int best = -1;
        float bestDistance = float.MaxValue;
        float range = Math.Max(0f, aggroRange);
        for (int i = 0; i < targets.Count; i++)
        {
            TargetSnapshot target = targets[i];
            if (!IsAttackable(target))
                continue;
            if (!attackBosses && target.Boss)
                continue;
            if (target.Distance < 0f || target.Distance > range)
                continue;
            if (target.Distance < bestDistance)
            {
                best = i;
                bestDistance = target.Distance;
            }
        }
        return best;
    }

    public static MinionStats ComputeStats(EnemySnapshot enemy, int damagePercent = DefaultDamagePercent, int healthPercent = DefaultHealthPercent)
    {
        int damage = Math.Clamp(RoundAway(Math.Max(0, enemy.Damage) * NormalizeDamagePercent(damagePercent) / 100f), MinDamage, MaxDamage);
        int life = Math.Clamp(RoundAway(Math.Max(0, enemy.LifeMax) * NormalizeHealthPercent(healthPercent) / 100f), MinLife, MaxLife);
        int defense = Math.Clamp(enemy.Defense, 0, MaxDefense);
        float knockBackResist = Math.Clamp(enemy.KnockBackResist, 0f, 1f);
        int width = Math.Clamp(enemy.Width, MinBodySize, MaxBodyWidth);
        int height = Math.Clamp(enemy.Height, MinBodySize, MaxBodyHeight);
        return new MinionStats(damage, life, defense, knockBackResist, width, height, enemy.Flying, enemy.Ranged);
    }

    public static MinionRecord SanitizeRecord(MinionRecord record)
    {
        int lifeMax = Math.Clamp(record.LifeMax, MinLife, MaxLife);
        int life = Math.Clamp(record.Life, 1, lifeMax);
        return new MinionRecord(
            record.OwnerName ?? "",
            Math.Max(0, record.SourceType),
            record.Flying,
            Enum.IsDefined(typeof(RangedStyle), record.Ranged) ? record.Ranged : RangedStyle.None,
            record.X,
            record.Y,
            Math.Clamp(record.Damage, MinDamage, MaxDamage),
            life,
            lifeMax,
            Math.Clamp(record.Defense, 0, MaxDefense),
            Math.Clamp(record.KnockBackResist, 0f, 1f),
            Math.Clamp(record.Width, MinBodySize, MaxBodyWidth),
            Math.Clamp(record.Height, MinBodySize, MaxBodyHeight));
    }

    public static int TickCooldown(int cooldownTicks) => cooldownTicks > 0 ? cooldownTicks - 1 : 0;

    public static bool ReadyToStrike(int cooldownTicks) => cooldownTicks <= 0;

    public static bool ShouldTeleport(float distanceToOwner) => distanceToOwner > TeleportDistancePixels;

    public static float FlankDirection(int index) => (index & 1) == 0 ? -1f : 1f;

    public static float StandOffDistance(int targetWidth, int minionWidth) =>
        targetWidth * 0.5f + minionWidth * 0.5f + StandOffPadding;

    public static float RangedStandOffDistance(int targetWidth, int minionWidth) =>
        targetWidth * 0.5f + minionWidth * 0.5f + RangedStandOffPadding;

    public static Vec2 AimVelocity(Vec2 from, Vec2 to, float speed)
    {
        Vec2 delta = to - from;
        float distance = delta.Length;
        if (distance < 0.0001f || speed <= 0f)
            return new Vec2(speed > 0f ? speed : 0f, 0f);
        return delta * (speed / distance);
    }

    /// <summary>
    /// Maps a charm failure to the localisation key shown to the player.
    /// </summary>
    public static string FailureMessageKey(ConvertFailure failure) => failure switch
    {
        ConvertFailure.MinionCap => "Mods.EnemyMinions.Messages.MaxMinions",
        ConvertFailure.Boss or ConvertFailure.Invulnerable or ConvertFailure.NotHostile => "Mods.EnemyMinions.Messages.CannotCharm",
        _ => "Mods.EnemyMinions.Messages.NoTarget",
    };

    /// <summary>
    /// Moves a velocity toward the desired direction and speed by at most the acceleration,
    /// slowing down close to the goal so the unit does not overshoot.
    /// </summary>
    public static Vec2 Approach(Vec2 currentVelocity, Vec2 currentPosition, Vec2 targetPosition, float maxSpeed, float acceleration)
    {
        if (maxSpeed <= 0f || acceleration <= 0f)
            return currentVelocity;

        Vec2 delta = targetPosition - currentPosition;
        float distance = delta.Length;
        Vec2 desired;
        if (distance < 0.0001f)
        {
            desired = Vec2.Zero;
        }
        else
        {
            // Brake within the acceleration budget so the unit arrives without orbiting its goal.
            float brakingSpeed = MathF.Sqrt(2f * acceleration * distance);
            float speed = Math.Min(maxSpeed, Math.Min(distance, brakingSpeed));
            desired = delta * (speed / distance);
        }

        Vec2 change = desired - currentVelocity;
        float changeLength = change.Length;
        if (changeLength <= acceleration || changeLength < 0.0001f)
            return desired;
        return currentVelocity + change * (acceleration / changeLength);
    }

    static int RoundAway(float value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);
}
