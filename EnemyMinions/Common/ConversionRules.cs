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
    NotOnRoster,
    TooStrong,
}

public enum CharmTier
{
    Basic = 0,
    Greater = 1,
    Master = 2,
    Celestial = 3,
}

/// <summary>
/// The point in progression an enemy belongs to. Each rank needs the charm tier with the same value.
/// </summary>
public enum EnemyRank
{
    PreHardmode = 0,
    Hardmode = 1,
    PostPlantera = 2,
    Lunar = 3,
}

/// <summary>
/// How much fighting a minion has seen. Rank comes from damage dealt and raises its damage and health.
/// </summary>
public enum Veterancy
{
    Recruit = 0,
    Veteran = 1,
    Elite = 2,
    Champion = 3,
}

/// <summary>
/// How a charmed enemy moves and fights.
/// </summary>
public enum MinionRole
{
    Brawler = 0,
    Hopper = 1,
    Flyer = 2,
    Shooter = 3,
    Guard = 4,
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
    Frost = 7,
    Cursed = 8,
    Ichor = 9,
}

/// <summary>
/// The debuff a ranged minion's shot applies. The mod maps each value to a vanilla buff.
/// </summary>
public enum ShotDebuff
{
    None = 0,
    OnFire = 1,
    Poisoned = 2,
    Frostburn = 3,
    CursedInferno = 4,
    Ichor = 5,
}

/// <summary>
/// One roster enemy: its progression rank, role, shot style when it shoots, whether it flies,
/// and how many minion slots it takes.
/// </summary>
public readonly record struct RosterEntry(EnemyRank Rank, MinionRole Role, RangedStyle Ranged, bool Flying, int SlotCost);

/// <summary>
/// How a ranged style fires: attack interval, shot speed, gravity per tick, enemies pierced,
/// whether the shot steers toward enemies, its damage as a percentage of minion damage and its debuff.
/// </summary>
public readonly record struct ShotProfile(int CooldownTicks, float Speed, float Gravity, int Pierce, bool Homing, int DamagePercent, ShotDebuff Debuff, int DebuffTicks);

public readonly record struct TargetSnapshot(
    bool Active,
    bool Friendly,
    bool TownNPC,
    bool Boss,
    bool Invulnerable,
    bool DontTakeDamage,
    bool IsCritter,
    float Distance,
    int RequiredTier = 0,
    int SlotCost = 1);

public readonly record struct EnemySnapshot(
    int LifeMax,
    int Damage,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height,
    RosterEntry Entry);

public readonly record struct MinionStats(
    int Damage,
    int MaxLife,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height,
    RosterEntry Entry);

public readonly record struct TargetChoice(int Index, ConvertFailure Failure, int RequiredTier = 0, int SlotsNeeded = 0, int SlotsFree = 0);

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
    RosterEntry Entry,
    float X,
    float Y,
    int Damage,
    int Life,
    int LifeMax,
    int Defense,
    float KnockBackResist,
    int Width,
    int Height,
    int Xp = 0);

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
    public const int MaxEffectiveMinions = 14;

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
    public const int CelestialSlotBonus = 5;
    public const int CelestialStatBonusPercent = 80;
    public const int CelestialRangePercent = 175;
    public const int CelestialCharmCount = 4;
    public const int MaxSlotCost = 3;
    public const int NeverCharmable = -1;

    public const int VeteranXp = 150;
    public const int EliteXp = 600;
    public const int ChampionXp = 1800;
    public const int MaxXp = 100000;
    public const int MaxXpGrant = 2000;
    public const int VeteranBonusPercent = 15;
    public const int EliteBonusPercent = 35;
    public const int ChampionBonusPercent = 60;

    public const int RallyRadiusTiles = 24;
    public const int RallyReachTiles = 70;
    public const float RallySpreadPixels = 22f;
    public const int RallySpreadSlots = 4;

    public const int MinDamage = 1;
    public const int MinLife = 20;
    public const int MaxDefense = 80;
    public const int MinBodySize = 16;
    public const int MaxBodyWidth = 160;
    public const int MaxBodyHeight = 200;

    public const int GuardDefenseBonus = 4;
    public const int GuardDefensePercent = 150;
    public const int GuardHealthPercent = 125;
    public const int GuardRadiusTiles = 14;
    public const float GuardFollowPixels = 36f;
    public const float GiveUpRangePixels = 1400f;
    public const float StandOffPadding = 10f;
    public const float RangedStandOffPadding = 120f;
    public const float FollowDistancePixels = 56f;
    public const float TeleportDistancePixels = 1000f;

    public const float GroundMoveSpeed = 5.0f;
    public const float GroundAcceleration = 0.3f;
    public const float FlyingMoveSpeed = 6.0f;
    public const float FlyingAcceleration = 0.35f;
    public const float GravityPerTick = 0.4f;
    public const float MaxFallSpeed = 12f;
    public const float JumpVelocity = -7.5f;
    public const int HopCooldownTicks = 26;
    public const float HopMaxSpeed = 5.5f;
    public const float HopVelocity = -6.5f;
    public const float HighHopVelocity = -9f;
    public const float HopGroundFriction = 0.8f;
    public const float HopSettleDistance = 20f;

    public static int NormalizeMaxMinions(int value) => Math.Clamp(value, MinMaxMinions, MaxMaxMinions);

    public static int NormalizeRangeTiles(int value) => Math.Clamp(value, MinRangeTiles, MaxRangeTiles);

    public static float RangePixels(int tiles) => NormalizeRangeTiles(tiles) * TilePixels;

    public static int NormalizeDamagePercent(int value) => Math.Clamp(value, MinDamagePercent, MaxDamagePercent);

    public static int NormalizeHealthPercent(int value) => Math.Clamp(value, MinHealthPercent, MaxHealthPercent);

    public static int NormalizeAggroRangeTiles(int value) => Math.Clamp(value, MinAggroRangeTiles, MaxAggroRangeTiles);

    public static float AggroRangePixels(int tiles) => NormalizeAggroRangeTiles(tiles) * TilePixels;

    public static CharmTier NormalizeTier(int tier) => (CharmTier)Math.Clamp(tier, (int)CharmTier.Basic, (int)CharmTier.Celestial);

    public static EnemyRank NormalizeRank(int rank) => (EnemyRank)Math.Clamp(rank, (int)EnemyRank.PreHardmode, (int)EnemyRank.Lunar);

    public static int TierSlotBonus(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterSlotBonus,
        CharmTier.Master => MasterSlotBonus,
        CharmTier.Celestial => CelestialSlotBonus,
        _ => 0,
    };

    public static int TierStatBonusPercent(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterStatBonusPercent,
        CharmTier.Master => MasterStatBonusPercent,
        CharmTier.Celestial => CelestialStatBonusPercent,
        _ => 0,
    };

    public static int TierRangePercent(CharmTier tier) => tier switch
    {
        CharmTier.Greater => GreaterRangePercent,
        CharmTier.Master => MasterRangePercent,
        CharmTier.Celestial => CelestialRangePercent,
        _ => 100,
    };

    /// <summary>
    /// The charm tier an enemy of this rank needs. With gating off every roster enemy needs only the basic charm.
    /// </summary>
    public static int RequiredTier(EnemyRank rank, bool gateByTier) => gateByTier ? (int)NormalizeRank((int)rank) : (int)CharmTier.Basic;

    /// <summary>
    /// The minion slots an enemy takes. With slot costs off every enemy takes one slot.
    /// </summary>
    public static int SlotCost(RosterEntry entry, bool largeEnemiesCostMore) =>
        largeEnemiesCostMore ? Math.Clamp(entry.SlotCost, 1, MaxSlotCost) : 1;

    /// <summary>
    /// Damage and health caps per rank, so a pre-Hardmode enemy charmed late stays a pre-Hardmode minion.
    /// </summary>
    public static int RankMaxDamage(EnemyRank rank) => NormalizeRank((int)rank) switch
    {
        EnemyRank.Hardmode => 80,
        EnemyRank.PostPlantera => 120,
        EnemyRank.Lunar => 170,
        _ => 40,
    };

    public static int RankMaxLife(EnemyRank rank) => NormalizeRank((int)rank) switch
    {
        EnemyRank.Hardmode => 900,
        EnemyRank.PostPlantera => 1600,
        EnemyRank.Lunar => 2400,
        _ => 400,
    };

    public static Veterancy NormalizeVeterancy(int rank) => (Veterancy)Math.Clamp(rank, (int)Veterancy.Recruit, (int)Veterancy.Champion);

    public static int NormalizeXp(int xp) => Math.Clamp(xp, 0, MaxXp);

    /// <summary>
    /// The rank a minion holds after dealing this much damage in total.
    /// </summary>
    public static Veterancy RankForXp(int xp) => NormalizeXp(xp) switch
    {
        >= ChampionXp => Veterancy.Champion,
        >= EliteXp => Veterancy.Elite,
        >= VeteranXp => Veterancy.Veteran,
        _ => Veterancy.Recruit,
    };

    public static int VeterancyBonusPercent(Veterancy rank) => NormalizeVeterancy((int)rank) switch
    {
        Veterancy.Veteran => VeteranBonusPercent,
        Veterancy.Elite => EliteBonusPercent,
        Veterancy.Champion => ChampionBonusPercent,
        _ => 0,
    };

    /// <summary>
    /// Moves a damage or health value from one rank's bonus to another's, so a promotion raises
    /// the stats the minion already has and a save and reload never compounds the bonus.
    /// </summary>
    public static int PromoteStat(int value, Veterancy from, Veterancy to) =>
        RoundAway(value * (100 + VeterancyBonusPercent(to)) / (100f + VeterancyBonusPercent(from)));

    /// <summary>
    /// A stage stat cap raised by a rank's bonus, so a ranked minion saved by the world is not clamped back down.
    /// </summary>
    static int VeteranCap(int cap, Veterancy rank) => RoundAway(cap * (100 + VeterancyBonusPercent(rank)) / 100f);

    /// <summary>
    /// Damage a minion's owner credits to it after a hit, never more than one hit can plausibly deal.
    /// </summary>
    public static int XpGain(int damageDealt) => Math.Clamp(damageDealt, 0, MaxXpGrant);

    /// <summary>
    /// Whether a shot's recorded source still names the same live, initialized minion. Comparing
    /// both the NPC slot and its identity stops a reused slot from receiving old shot experience.
    /// </summary>
    public static bool IsSameSourceMinion(int sourceIndex, int sourceId, int minionIndex, int minionId, bool active, bool initialized) =>
        active
        && initialized
        && sourceIndex >= 0
        && sourceIndex == minionIndex
        && sourceId > 0
        && sourceId == minionId;

    /// <summary>
    /// How far from its banner a rallied minion looks for enemies. Nothing outside the rally radius is engaged.
    /// </summary>
    public static float RallyAttackRangePixels(MinionRole role, int aggroRangeTiles) =>
        Math.Min(AttackRangePixels(role, aggroRangeTiles), RallyRadiusTiles * TilePixels);

    public static bool RallyPlantAllowed(float distancePixels) =>
        distancePixels >= 0f && distancePixels <= RallyReachTiles * TilePixels;

    /// <summary>
    /// Where a rallied minion stands beside its banner, spread by index so a squad does not stack.
    /// </summary>
    public static float RallyOffset(int index)
    {
        int slot = ((index >> 1) % RallySpreadSlots + RallySpreadSlots) % RallySpreadSlots;
        return FlankDirection(index) * (RallySpreadPixels * (slot + 1));
    }

    public static int MeleeCooldownTicks(MinionRole role) => role switch
    {
        MinionRole.Flyer => 20,
        MinionRole.Hopper => 30,
        MinionRole.Guard => 30,
        _ => 24,
    };

    public static ShotProfile ShotFor(RangedStyle style) => style switch
    {
        RangedStyle.Arrow => new ShotProfile(30, 10f, 0.08f, 1, false, 100, ShotDebuff.None, 0),
        RangedStyle.Gun => new ShotProfile(20, 14f, 0f, 1, false, 85, ShotDebuff.None, 0),
        RangedStyle.Magic => new ShotProfile(36, 7f, 0f, 1, true, 120, ShotDebuff.None, 0),
        RangedStyle.Fire => new ShotProfile(34, 8f, 0f, 1, false, 100, ShotDebuff.OnFire, 180),
        RangedStyle.Sting => new ShotProfile(26, 9f, 0f, 1, false, 90, ShotDebuff.Poisoned, 240),
        RangedStyle.Bone => new ShotProfile(40, 9f, 0.2f, 2, false, 110, ShotDebuff.None, 0),
        RangedStyle.Frost => new ShotProfile(34, 9f, 0.05f, 1, false, 100, ShotDebuff.Frostburn, 180),
        RangedStyle.Cursed => new ShotProfile(34, 8f, 0f, 2, false, 100, ShotDebuff.CursedInferno, 180),
        RangedStyle.Ichor => new ShotProfile(30, 9f, 0.1f, 1, false, 90, ShotDebuff.Ichor, 300),
        _ => new ShotProfile(24, 8.5f, 0f, 1, false, 100, ShotDebuff.None, 0),
    };

    /// <summary>
    /// A shot's damage from the minion's damage and the shot style, kept within the enemy's stage cap.
    /// </summary>
    public static int ShotDamage(int minionDamage, RangedStyle style, EnemyRank rank, Veterancy veterancy = Veterancy.Recruit) =>
        Math.Clamp(RoundAway(minionDamage * ShotFor(style).DamagePercent / 100f), MinDamage, VeteranCap(RankMaxDamage(rank), veterancy));

    /// <summary>
    /// How far a minion looks for enemies. Guards only fight enemies close to their owner.
    /// </summary>
    public static float AttackRangePixels(MinionRole role, int aggroRangeTiles) =>
        role == MinionRole.Guard
            ? Math.Min(AggroRangePixels(aggroRangeTiles), GuardRadiusTiles * TilePixels)
            : AggroRangePixels(aggroRangeTiles);

    public static bool MeasuresFromOwner(MinionRole role) => role == MinionRole.Guard;

    /// <summary>
    /// The launch velocity for a hop toward the goal. Hops go higher when the goal is above.
    /// </summary>
    public static Vec2 HopToward(Vec2 from, Vec2 goal)
    {
        float dx = goal.X - from.X;
        float vx = Math.Clamp(dx * 0.06f, -HopMaxSpeed, HopMaxSpeed);
        float vy = goal.Y < from.Y - 32f ? HighHopVelocity : HopVelocity;
        return new Vec2(vx, vy);
    }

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

    public static int CharmCount(CharmTier tier) => tier switch
    {
        CharmTier.Master => MasterCharmCount,
        CharmTier.Celestial => CelestialCharmCount,
        _ => 1,
    };

    public static bool IsAttackable(TargetSnapshot target) =>
        target.Active
        && !target.Friendly
        && !target.TownNPC
        && !target.IsCritter
        && !target.Invulnerable
        && !target.DontTakeDamage;

    public static ConvertFailure ValidateTarget(TargetSnapshot target, int usedSlots, int maxSlots, float rangePixels, CharmTier tier)
    {
        if (!target.Active)
            return ConvertFailure.NoTarget;
        if (target.Distance < 0f || target.Distance > Math.Max(0f, rangePixels))
            return ConvertFailure.OutOfRange;
        if (target.Friendly || target.TownNPC || target.IsCritter)
            return ConvertFailure.NotHostile;
        if (target.Boss)
            return ConvertFailure.Boss;
        if (target.Invulnerable || target.DontTakeDamage)
            return ConvertFailure.Invulnerable;
        if (target.RequiredTier < 0)
            return ConvertFailure.NotOnRoster;
        if (target.RequiredTier > (int)tier)
            return ConvertFailure.TooStrong;
        int cap = Math.Clamp(maxSlots, MinMaxMinions, MaxEffectiveMinions);
        if (usedSlots + Math.Max(1, target.SlotCost) > cap)
            return ConvertFailure.MinionCap;
        return ConvertFailure.None;
    }

    /// <summary>
    /// How useful a failure is to report, lowest first: a fix the player can make (a better
    /// charm, a free slot) beats an enemy that can never be charmed, which beats a friendly or
    /// critter, which beats nothing in range.
    /// </summary>
    static int FailurePriority(ConvertFailure failure) => failure switch
    {
        ConvertFailure.TooStrong or ConvertFailure.MinionCap => 0,
        ConvertFailure.NotHostile => 2,
        ConvertFailure.OutOfRange => 3,
        _ => 1,
    };

    /// <summary>
    /// Picks the nearest enemy that can be charmed. If none can be charmed, reports the most
    /// useful failure, nearest first, so the player gets a message that matches what they aimed at.
    /// </summary>
    public static TargetChoice ChooseConvertTarget(IReadOnlyList<TargetSnapshot> targets, int usedSlots, int maxSlots, float rangePixels, CharmTier tier)
    {
        if (targets == null)
            return new TargetChoice(-1, ConvertFailure.NoTarget);

        int best = -1;
        float bestDistance = float.MaxValue;
        ConvertFailure nearestFailure = ConvertFailure.NoTarget;
        int nearestFailureTier = 0;
        int nearestFailureSlots = 0;
        float nearestFailureDistance = float.MaxValue;

        for (int i = 0; i < targets.Count; i++)
        {
            TargetSnapshot target = targets[i];
            if (!target.Active)
                continue;

            ConvertFailure failure = ValidateTarget(target, usedSlots, maxSlots, rangePixels, tier);
            if (failure == ConvertFailure.None)
            {
                if (target.Distance < bestDistance)
                {
                    best = i;
                    bestDistance = target.Distance;
                }
            }
            else if (failure != ConvertFailure.NoTarget
                && (nearestFailure == ConvertFailure.NoTarget
                    || FailurePriority(failure) < FailurePriority(nearestFailure)
                    || (FailurePriority(failure) == FailurePriority(nearestFailure) && target.Distance < nearestFailureDistance)))
            {
                nearestFailure = failure;
                nearestFailureTier = target.RequiredTier;
                nearestFailureSlots = Math.Max(1, target.SlotCost);
                nearestFailureDistance = target.Distance;
            }
        }

        return best >= 0
            ? new TargetChoice(best, ConvertFailure.None, targets[best].RequiredTier)
            : new TargetChoice(-1, nearestFailure, nearestFailureTier, nearestFailureSlots,
                Math.Max(0, Math.Clamp(maxSlots, MinMaxMinions, MaxEffectiveMinions) - usedSlots));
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
        RosterEntry entry = SanitizeEntry(enemy.Entry);
        bool guard = entry.Role == MinionRole.Guard;
        int lifePercent = NormalizeHealthPercent(healthPercent) * (guard ? GuardHealthPercent : 100) / 100;
        int damage = Math.Clamp(RoundAway(Math.Max(0, enemy.Damage) * NormalizeDamagePercent(damagePercent) / 100f), MinDamage, RankMaxDamage(entry.Rank));
        int life = Math.Clamp(RoundAway(Math.Max(0, enemy.LifeMax) * lifePercent / 100f), MinLife, RankMaxLife(entry.Rank));
        int baseDefense = Math.Max(0, enemy.Defense);
        int defense = Math.Clamp(guard ? baseDefense * GuardDefensePercent / 100 + GuardDefenseBonus : baseDefense, 0, MaxDefense);
        float knockBackResist = guard ? 0f : Math.Clamp(enemy.KnockBackResist, 0f, 1f);
        int width = Math.Clamp(enemy.Width, MinBodySize, MaxBodyWidth);
        int height = Math.Clamp(enemy.Height, MinBodySize, MaxBodyHeight);
        return new MinionStats(damage, life, defense, knockBackResist, width, height, entry);
    }

    /// <summary>
    /// Keeps an entry's enums and slot cost inside their defined ranges. Flyers always fly;
    /// brawlers, hoppers and guards always walk; shooters keep their own flag.
    /// </summary>
    public static RosterEntry SanitizeEntry(RosterEntry entry)
    {
        EnemyRank rank = NormalizeRank((int)entry.Rank);
        MinionRole role = Enum.IsDefined(typeof(MinionRole), entry.Role) ? entry.Role : MinionRole.Brawler;
        RangedStyle ranged = role == MinionRole.Shooter && Enum.IsDefined(typeof(RangedStyle), entry.Ranged) && entry.Ranged != RangedStyle.None
            ? entry.Ranged
            : RangedStyle.None;
        if (role == MinionRole.Shooter && ranged == RangedStyle.None)
            role = entry.Flying ? MinionRole.Flyer : MinionRole.Brawler;
        bool flying = role == MinionRole.Flyer || (role == MinionRole.Shooter && entry.Flying);
        return new RosterEntry(rank, role, ranged, flying, Math.Clamp(entry.SlotCost, 1, MaxSlotCost));
    }

    /// <summary>
    /// The role an enemy outside the roster gets from its movement: flyers fly, everything else walks.
    /// </summary>
    public static RosterEntry UnlistedEntry(EnemyRank rank, bool flying) =>
        new(NormalizeRank((int)rank), flying ? MinionRole.Flyer : MinionRole.Brawler, RangedStyle.None, flying, 1);

    public static MinionRecord SanitizeRecord(MinionRecord record)
    {
        RosterEntry entry = SanitizeEntry(record.Entry);
        Veterancy veterancy = RankForXp(record.Xp);
        int lifeMax = Math.Clamp(record.LifeMax, MinLife, VeteranCap(RankMaxLife(entry.Rank), veterancy));
        int life = Math.Clamp(record.Life, 1, lifeMax);
        return new MinionRecord(
            record.OwnerName ?? "",
            Math.Max(0, record.SourceType),
            entry,
            record.X,
            record.Y,
            Math.Clamp(record.Damage, MinDamage, VeteranCap(RankMaxDamage(entry.Rank), veterancy)),
            life,
            lifeMax,
            Math.Clamp(record.Defense, 0, MaxDefense),
            Math.Clamp(record.KnockBackResist, 0f, 1f),
            Math.Clamp(record.Width, MinBodySize, MaxBodyWidth),
            Math.Clamp(record.Height, MinBodySize, MaxBodyHeight),
            NormalizeXp(record.Xp));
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
    /// Aims a shot that falls by gravity each update: aims above the target by the drop over the
    /// straight-line flight time so arcing arrows, bones and snowballs land near it.
    /// </summary>
    public static Vec2 AimWithDrop(Vec2 from, Vec2 to, float speed, float gravity)
    {
        if (gravity <= 0f || speed <= 0f)
            return AimVelocity(from, to, speed);
        float flightTicks = (to - from).Length / speed;
        float drop = 0.5f * gravity * flightTicks * flightTicks;
        return AimVelocity(from, new Vec2(to.X, to.Y - drop), speed);
    }

    /// <summary>
    /// Maps a charm failure to the localisation key shown to the player.
    /// </summary>
    public static string FailureMessageKey(ConvertFailure failure, int slotsFree = 0) => failure switch
    {
        ConvertFailure.MinionCap when slotsFree > 0 => "Mods.EnemyMinions.Messages.NeedsSlots",
        ConvertFailure.MinionCap => "Mods.EnemyMinions.Messages.MaxMinions",
        ConvertFailure.TooStrong => "Mods.EnemyMinions.Messages.TooStrong",
        ConvertFailure.Boss or ConvertFailure.Invulnerable or ConvertFailure.NotHostile or ConvertFailure.NotOnRoster => "Mods.EnemyMinions.Messages.CannotCharm",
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
