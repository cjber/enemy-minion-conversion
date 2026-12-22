using System;
using System.Collections.Generic;
using EnemyMinions.Common;

var failures = 0;
var passed = 0;

void Check(string name, bool condition)
{
    if (condition)
    {
        passed++;
    }
    else
    {
        failures++;
        Console.WriteLine($"FAIL {name}");
    }
}

TargetSnapshot Target(
    bool active = true,
    bool friendly = false,
    bool town = false,
    bool boss = false,
    bool invulnerable = false,
    bool dontTakeDamage = false,
    bool critter = false,
    float distance = 100f,
    int requiredTier = 0,
    int slotCost = 1) =>
    new(active, friendly, town, boss, invulnerable, dontTakeDamage, critter, distance, requiredTier, slotCost);

RosterEntry walker = new(EnemyRank.PreHardmode, MinionRole.Brawler, RangedStyle.None, false, 1);
RosterEntry flyer = new(EnemyRank.PreHardmode, MinionRole.Flyer, RangedStyle.None, true, 1);

// Config clamping and range
Check("default max minions is 3", ConversionRules.DefaultMaxMinions == 3);
Check("max minions clamps low", ConversionRules.NormalizeMaxMinions(0) == ConversionRules.MinMaxMinions);
Check("max minions clamps high", ConversionRules.NormalizeMaxMinions(99) == ConversionRules.MaxMaxMinions);
Check("max minions keeps valid value", ConversionRules.NormalizeMaxMinions(5) == 5);
Check("range clamps low", ConversionRules.NormalizeRangeTiles(1) == ConversionRules.MinRangeTiles);
Check("range clamps high", ConversionRules.NormalizeRangeTiles(500) == ConversionRules.MaxRangeTiles);
Check("range tiles convert to pixels", ConversionRules.RangePixels(45) == 45 * 16);
Check("range uses clamped tiles", ConversionRules.RangePixels(1) == ConversionRules.MinRangeTiles * 16);
Check("default damage percent is 60", ConversionRules.DefaultDamagePercent == 60);
Check("damage percent clamps low", ConversionRules.NormalizeDamagePercent(1) == ConversionRules.MinDamagePercent);
Check("damage percent clamps high", ConversionRules.NormalizeDamagePercent(500) == ConversionRules.MaxDamagePercent);
Check("damage percent keeps valid value", ConversionRules.NormalizeDamagePercent(125) == 125);
Check("default health percent is 80", ConversionRules.DefaultHealthPercent == 80);
Check("health percent clamps low", ConversionRules.NormalizeHealthPercent(1) == ConversionRules.MinHealthPercent);
Check("health percent clamps high", ConversionRules.NormalizeHealthPercent(500) == ConversionRules.MaxHealthPercent);
Check("default aggro range is 40 tiles", ConversionRules.DefaultAggroRangeTiles == 40);
Check("aggro range clamps low", ConversionRules.NormalizeAggroRangeTiles(1) == ConversionRules.MinAggroRangeTiles);
Check("aggro range clamps high", ConversionRules.NormalizeAggroRangeTiles(500) == ConversionRules.MaxAggroRangeTiles);
Check("aggro range tiles convert to pixels", ConversionRules.AggroRangePixels(25) == 25 * 16);

// Target validation
Check("ordinary enemy in range can be charmed",
    ConversionRules.ValidateTarget(Target(), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.None);
Check("inactive target gives no target",
    ConversionRules.ValidateTarget(Target(active: false), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.NoTarget);
Check("friendly NPC is not hostile",
    ConversionRules.ValidateTarget(Target(friendly: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.NotHostile);
Check("town NPC is not hostile",
    ConversionRules.ValidateTarget(Target(town: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.NotHostile);
Check("critter is not hostile",
    ConversionRules.ValidateTarget(Target(critter: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.NotHostile);
Check("boss cannot be charmed",
    ConversionRules.ValidateTarget(Target(boss: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.Boss);
Check("invulnerable enemy cannot be charmed",
    ConversionRules.ValidateTarget(Target(invulnerable: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.Invulnerable);
Check("target that takes no damage cannot be charmed",
    ConversionRules.ValidateTarget(Target(dontTakeDamage: true), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.Invulnerable);
Check("target beyond range is out of range",
    ConversionRules.ValidateTarget(Target(distance: 721f), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.OutOfRange);
Check("target exactly at range is allowed",
    ConversionRules.ValidateTarget(Target(distance: 720f), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.None);
Check("target at minion cap is refused",
    ConversionRules.ValidateTarget(Target(), 3, 3, 720f, CharmTier.Basic) == ConvertFailure.MinionCap);
Check("one below cap is allowed",
    ConversionRules.ValidateTarget(Target(), 2, 3, 720f, CharmTier.Basic) == ConvertFailure.None);

// Nearest-target choice
var targets = new List<TargetSnapshot>
{
    Target(distance: 300f, friendly: true),
    Target(distance: 250f),
    Target(distance: 90f),
};
TargetChoice near = ConversionRules.ChooseConvertTarget(targets, 0, 3, 720f, CharmTier.Basic);
Check("nearest convertible enemy is chosen", near.Index == 2 && near.Failure == ConvertFailure.None);

var bossBehind = new List<TargetSnapshot>
{
    Target(distance: 50f, boss: true),
    Target(distance: 200f),
};
TargetChoice skipBoss = ConversionRules.ChooseConvertTarget(bossBehind, 0, 3, 720f, CharmTier.Basic);
Check("a boss in front does not block charming a zombie behind it", skipBoss.Index == 1 && skipBoss.Failure == ConvertFailure.None);

var onlyBoss = new List<TargetSnapshot> { Target(distance: 50f, boss: true) };
TargetChoice bossOnly = ConversionRules.ChooseConvertTarget(onlyBoss, 0, 3, 720f, CharmTier.Basic);
Check("only a boss reports boss failure", bossOnly.Index == -1 && bossOnly.Failure == ConvertFailure.Boss);

var outOfRange = new List<TargetSnapshot> { Target(distance: 800f) };
TargetChoice farAway = ConversionRules.ChooseConvertTarget(outOfRange, 0, 3, 720f, CharmTier.Basic);
Check("enemy outside range reports out of range", farAway.Index == -1 && farAway.Failure == ConvertFailure.OutOfRange);

var full = new List<TargetSnapshot> { Target(distance: 100f) };
TargetChoice capped = ConversionRules.ChooseConvertTarget(full, 3, 3, 720f, CharmTier.Basic);
Check("full minion slots report minion cap", capped.Index == -1 && capped.Failure == ConvertFailure.MinionCap);

var tortoise = new List<TargetSnapshot> { Target(distance: 100f) with { SlotCost = 2 } };
TargetChoice oneFree = ConversionRules.ChooseConvertTarget(tortoise, 5, 6, 720f, CharmTier.Basic);
Check("a large enemy with one slot free reports the slots it needs",
    oneFree.Failure == ConvertFailure.MinionCap && oneFree.SlotsNeeded == 2 && oneFree.SlotsFree == 1);
Check("a large enemy with one slot free is not told the roster is full",
    ConversionRules.FailureMessageKey(oneFree.Failure, oneFree.SlotsFree) == "Mods.EnemyMinions.Messages.NeedsSlots");
Check("holding a smaller charm than the roster reports no free slots",
    ConversionRules.ChooseConvertTarget(tortoise, 5, 4, 720f, CharmTier.Basic).SlotsFree == 0);

var empty = new List<TargetSnapshot> { Target(active: false), Target(distance: 500f, friendly: true) };
TargetChoice none = ConversionRules.ChooseConvertTarget(empty, 0, 3, 720f, CharmTier.Basic);
Check("no hostile enemy reports not hostile", none.Index == -1 && none.Failure == ConvertFailure.NotHostile);

// Attack targeting allows bosses but not friendly or invulnerable NPCs
var attackTargets = new List<TargetSnapshot>
{
    Target(distance: 100f, friendly: true),
    Target(distance: 150f, boss: true),
    Target(distance: 300f),
    Target(distance: 50f, invulnerable: true),
    Target(distance: 900f),
};
Check("minions can target bosses", ConversionRules.IsAttackable(Target(boss: true)));
Check("minions skip friendly and invulnerable NPCs in attack selection",
    ConversionRules.PickAttackTarget(attackTargets, ConversionRules.AggroRangePixels(40)) == 1);
Check("attack selection ignores targets beyond aggro range",
    ConversionRules.PickAttackTarget(new List<TargetSnapshot> { Target(distance: 700f) }, 640f) == -1);
Check("attack selection works with null", ConversionRules.PickAttackTarget(null, 640f) == -1);
var bossAndEnemy = new List<TargetSnapshot>
{
    Target(distance: 50f, boss: true),
    Target(distance: 200f),
};
Check("attack selection picks the boss by default",
    ConversionRules.PickAttackTarget(bossAndEnemy, 640f) == 0);
Check("attack selection skips the boss when boss attacks are off",
    ConversionRules.PickAttackTarget(bossAndEnemy, 640f, false) == 1);
Check("attack selection with boss attacks off and only a boss picks nothing",
    ConversionRules.PickAttackTarget(new List<TargetSnapshot> { Target(boss: true) }, 640f, false) == -1);

// Enemy stats to minion stats
MinionStats zombie = ConversionRules.ComputeStats(new EnemySnapshot(45, 20, 5, 0.5f, 18, 40, walker));
Check("zombie minion damage is 60 percent of enemy damage", zombie.Damage == 12);
Check("zombie minion health is 80 percent of enemy health", zombie.MaxLife == 36);
Check("zombie minion keeps defense", zombie.Defense == 5);
Check("zombie minion keeps knockback resist", Math.Abs(zombie.KnockBackResist - 0.5f) < 0.0001f);
Check("zombie minion keeps body size", zombie.Width == 18 && zombie.Height == 40);
Check("zombie minion walks", !zombie.Entry.Flying);

MinionStats demonEye = ConversionRules.ComputeStats(new EnemySnapshot(60, 18, 0, 0.8f, 30, 30, flyer));
Check("demon eye minion damage rounds away from zero", demonEye.Damage == 11);
Check("demon eye minion health is 48", demonEye.MaxLife == 48);
Check("demon eye minion flies", demonEye.Entry.Flying);

MinionStats boosted = ConversionRules.ComputeStats(new EnemySnapshot(45, 20, 5, 0.5f, 18, 40, walker), 150, 200);
Check("damage percent scales minion damage", boosted.Damage == 30);
Check("health percent scales minion health", boosted.MaxLife == 90);
MinionStats reduced = ConversionRules.ComputeStats(new EnemySnapshot(45, 20, 5, 0.5f, 18, 40, walker), 1, 1);
Check("out of range percentages clamp to the minimum", reduced.Damage == 5 && reduced.MaxLife == 20);
MinionStats cappedScale = ConversionRules.ComputeStats(new EnemySnapshot(1000, 100, 5, 0.5f, 18, 40, walker), 999, 999);
Check("out of range percentages clamp to the pre-Hardmode caps", cappedScale.Damage == 40 && cappedScale.MaxLife == 400);

MinionStats tiny = ConversionRules.ComputeStats(new EnemySnapshot(5, 1, -10, 2f, 4, 4, walker));
Check("weak enemy minion damage has floor 1", tiny.Damage == ConversionRules.MinDamage);
Check("weak enemy minion life has floor 20", tiny.MaxLife == ConversionRules.MinLife);
Check("negative defense clamps to zero", tiny.Defense == 0);
Check("knockback resist clamps high", tiny.KnockBackResist == 1f);
Check("body size clamps low", tiny.Width == ConversionRules.MinBodySize && tiny.Height == ConversionRules.MinBodySize);

MinionStats giant = ConversionRules.ComputeStats(new EnemySnapshot(5000, 999, 120, -1f, 400, 400, walker));
Check("huge pre-Hardmode enemy damage clamps at its rank cap", giant.Damage == ConversionRules.RankMaxDamage(EnemyRank.PreHardmode));
Check("huge pre-Hardmode enemy life clamps at its rank cap", giant.MaxLife == ConversionRules.RankMaxLife(EnemyRank.PreHardmode));
Check("huge enemy minion defense clamps at the defense cap", giant.Defense == ConversionRules.MaxDefense);
MinionStats lunarGiant = ConversionRules.ComputeStats(new EnemySnapshot(5000, 999, 120, 0f, 40, 40, walker with { Rank = EnemyRank.Lunar }));
Check("rank caps rise with progression",
    lunarGiant.Damage == ConversionRules.RankMaxDamage(EnemyRank.Lunar)
    && ConversionRules.RankMaxDamage(EnemyRank.PreHardmode) < ConversionRules.RankMaxDamage(EnemyRank.Hardmode)
    && ConversionRules.RankMaxDamage(EnemyRank.Hardmode) < ConversionRules.RankMaxDamage(EnemyRank.PostPlantera)
    && ConversionRules.RankMaxDamage(EnemyRank.PostPlantera) < ConversionRules.RankMaxDamage(EnemyRank.Lunar)
    && ConversionRules.RankMaxLife(EnemyRank.PreHardmode) < ConversionRules.RankMaxLife(EnemyRank.Lunar));

RosterEntry guardEntry = new(EnemyRank.PreHardmode, MinionRole.Guard, RangedStyle.None, false, 1);
MinionStats guard = ConversionRules.ComputeStats(new EnemySnapshot(100, 20, 10, 0.5f, 18, 40, guardEntry));
Check("guards get extra defense and health and cannot be knocked back",
    guard.Defense == 10 * ConversionRules.GuardDefensePercent / 100 + ConversionRules.GuardDefenseBonus
    && guard.MaxLife == 100
    && guard.KnockBackResist == 0f);
Check("guards only fight enemies close to their owner",
    ConversionRules.AttackRangePixels(MinionRole.Guard, 40) == ConversionRules.GuardRadiusTiles * 16
    && ConversionRules.AttackRangePixels(MinionRole.Brawler, 40) == 40 * 16
    && ConversionRules.MeasuresFromOwner(MinionRole.Guard)
    && !ConversionRules.MeasuresFromOwner(MinionRole.Shooter));
Check("negative knockback resist clamps to zero", giant.KnockBackResist == 0f);
Check("body size clamps high", giant.Width == ConversionRules.MaxBodyWidth && giant.Height == ConversionRules.MaxBodyHeight);

// Charm tiers: slots, stat bonus, range and multi-charm count
Check("basic charm adds no slots or stats", ConversionRules.TierSlotBonus(CharmTier.Basic) == 0 && ConversionRules.TierStatBonusPercent(CharmTier.Basic) == 0);
Check("greater charm adds one slot", ConversionRules.TierSlotBonus(CharmTier.Greater) == 1 && ConversionRules.EffectiveMaxMinions(3, CharmTier.Greater) == 4);
Check("master charm adds three slots", ConversionRules.TierSlotBonus(CharmTier.Master) == 3 && ConversionRules.EffectiveMaxMinions(3, CharmTier.Master) == 6);
Check("tier stat bonus scales configured percentages", ConversionRules.EffectiveDamagePercent(60, CharmTier.Greater) == 80 && ConversionRules.EffectiveHealthPercent(80, CharmTier.Master) == 130);
Check("tier stat bonus clamps at the configured maximum", ConversionRules.EffectiveDamagePercent(200, CharmTier.Master) == ConversionRules.MaxDamagePercent);
Check("tier range scales configured tiles", ConversionRules.EffectiveRangeTiles(45, CharmTier.Basic) == 45 && ConversionRules.EffectiveRangeTiles(45, CharmTier.Master) == 68);
Check("tier range pixels scale by the tier percentage", Math.Abs(ConversionRules.EffectiveRangePixels(45, CharmTier.Greater) - 45 * 16 * 1.2f) < 0.01f);
Check("celestial charm adds five slots", ConversionRules.EffectiveMaxMinions(3, CharmTier.Celestial) == 8 && ConversionRules.EffectiveMaxMinions(9, CharmTier.Celestial) == ConversionRules.MaxEffectiveMinions);
Check("master and celestial charms convert several enemies at once",
    ConversionRules.CharmCount(CharmTier.Basic) == 1 && ConversionRules.CharmCount(CharmTier.Greater) == 1
    && ConversionRules.CharmCount(CharmTier.Master) == 3 && ConversionRules.CharmCount(CharmTier.Celestial) == 4);
Check("tier normalisation clamps out of range values", ConversionRules.NormalizeTier(-2) == CharmTier.Basic && ConversionRules.NormalizeTier(9) == CharmTier.Celestial);
Check("tier effective cap allows values above the config maximum", ConversionRules.ValidateTarget(Target(), 10, 12, 720f, CharmTier.Basic) == ConvertFailure.None);
RosterEntry archerEntry = new(EnemyRank.Hardmode, MinionRole.Shooter, RangedStyle.Arrow, false, 1);
Check("ranged style carries through stats", ConversionRules.ComputeStats(new EnemySnapshot(80, 20, 4, 0.5f, 20, 40, archerEntry)).Entry.Ranged == RangedStyle.Arrow);

// Progression gating and slot cost
Check("each rank needs its matching charm when gating is on",
    ConversionRules.RequiredTier(EnemyRank.PreHardmode, true) == (int)CharmTier.Basic
    && ConversionRules.RequiredTier(EnemyRank.Hardmode, true) == (int)CharmTier.Greater
    && ConversionRules.RequiredTier(EnemyRank.PostPlantera, true) == (int)CharmTier.Master
    && ConversionRules.RequiredTier(EnemyRank.Lunar, true) == (int)CharmTier.Celestial);
Check("every rank needs only the basic charm when gating is off", ConversionRules.RequiredTier(EnemyRank.Lunar, false) == (int)CharmTier.Basic);
Check("a weaker charm reports the enemy is too strong",
    ConversionRules.ValidateTarget(Target(requiredTier: 1), 0, 3, 720f, CharmTier.Basic) == ConvertFailure.TooStrong
    && ConversionRules.ValidateTarget(Target(requiredTier: 1), 0, 3, 720f, CharmTier.Greater) == ConvertFailure.None);
Check("an enemy off the roster cannot be charmed by any charm",
    ConversionRules.ValidateTarget(Target(requiredTier: ConversionRules.NeverCharmable), 0, 3, 720f, CharmTier.Celestial) == ConvertFailure.NotOnRoster);
Check("a two slot enemy needs two free slots",
    ConversionRules.ValidateTarget(Target(slotCost: 2), 2, 3, 720f, CharmTier.Basic) == ConvertFailure.MinionCap
    && ConversionRules.ValidateTarget(Target(slotCost: 2), 1, 3, 720f, CharmTier.Basic) == ConvertFailure.None);
TargetChoice gated = ConversionRules.ChooseConvertTarget(
    new List<TargetSnapshot> { Target(distance: 50f, requiredTier: 2), Target(distance: 300f, requiredTier: 0) }, 0, 3, 720f, CharmTier.Basic);
Check("a too strong enemy in front does not block a weaker one behind it", gated.Index == 1 && gated.Failure == ConvertFailure.None);
TargetChoice onlyStrong = ConversionRules.ChooseConvertTarget(new List<TargetSnapshot> { Target(distance: 50f, requiredTier: 2) }, 0, 3, 720f, CharmTier.Basic);
TargetChoice behindFriend = ConversionRules.ChooseConvertTarget(
    new List<TargetSnapshot> { Target(distance: 20f, friendly: true), Target(distance: 50f, requiredTier: 1) }, 0, 3, 720f, CharmTier.Basic);
Check("a too strong enemy is reported over a nearer friendly",
    behindFriend.Failure == ConvertFailure.TooStrong && behindFriend.RequiredTier == 1);
TargetChoice offRosterFar = ConversionRules.ChooseConvertTarget(
    new List<TargetSnapshot> { Target(distance: 5000f, requiredTier: ConversionRules.NeverCharmable) }, 0, 3, 720f, CharmTier.Basic);
Check("an uncharmable enemy out of range reports nothing in range", offRosterFar.Failure == ConvertFailure.OutOfRange);
TargetChoice friendOverFar = ConversionRules.ChooseConvertTarget(
    new List<TargetSnapshot> { Target(distance: 100f, critter: true), Target(distance: 900f) }, 0, 3, 720f, CharmTier.Basic);
Check("a critter in range is reported over an enemy out of range", friendOverFar.Failure == ConvertFailure.NotHostile);
Check("only a too strong enemy reports the charm it needs",
    onlyStrong.Index == -1 && onlyStrong.Failure == ConvertFailure.TooStrong && onlyStrong.RequiredTier == 2);
RosterEntry big = walker with { SlotCost = 2 };
Check("large enemy slot cost follows the config", ConversionRules.SlotCost(big, true) == 2 && ConversionRules.SlotCost(big, false) == 1);
Check("slot cost clamps to the allowed range", ConversionRules.SlotCost(walker with { SlotCost = 9 }, true) == ConversionRules.MaxSlotCost);
Check("too strong failure shows the too strong message", ConversionRules.FailureMessageKey(ConvertFailure.TooStrong) == "Mods.EnemyMinions.Messages.TooStrong");
Check("off roster failure shows cannot charm", ConversionRules.FailureMessageKey(ConvertFailure.NotOnRoster) == "Mods.EnemyMinions.Messages.CannotCharm");

// Roster entries stay consistent
Check("a shooter without a shot style becomes a brawler or flyer",
    ConversionRules.SanitizeEntry(new RosterEntry(EnemyRank.Hardmode, MinionRole.Shooter, RangedStyle.None, false, 1)).Role == MinionRole.Brawler
    && ConversionRules.SanitizeEntry(new RosterEntry(EnemyRank.Hardmode, MinionRole.Shooter, RangedStyle.None, true, 1)).Role == MinionRole.Flyer);
Check("flyers always fly and walkers never do",
    ConversionRules.SanitizeEntry(flyer with { Flying = false }).Flying
    && !ConversionRules.SanitizeEntry(walker with { Flying = true }).Flying);
Check("a melee role drops a stray shot style", ConversionRules.SanitizeEntry(walker with { Ranged = RangedStyle.Gun }).Ranged == RangedStyle.None);
Check("bad saved role, rank and style values are repaired",
    ConversionRules.SanitizeEntry(new RosterEntry((EnemyRank)9, (MinionRole)42, (RangedStyle)77, false, 0)) == new RosterEntry(EnemyRank.Lunar, MinionRole.Brawler, RangedStyle.None, false, 1));
Check("modded enemies get a plain brawler or flyer entry",
    ConversionRules.UnlistedEntry(EnemyRank.Hardmode, true) == new RosterEntry(EnemyRank.Hardmode, MinionRole.Flyer, RangedStyle.None, true, 1)
    && ConversionRules.UnlistedEntry(EnemyRank.Hardmode, false).Role == MinionRole.Brawler);

// Shot styles
foreach (RangedStyle style in Enum.GetValues<RangedStyle>())
{
    ShotProfile shot = ConversionRules.ShotFor(style);
    Check($"{style} shot has sane values", shot.CooldownTicks > 0 && shot.Speed > 0f && shot.Gravity >= 0f && shot.Pierce >= 1 && shot.DamagePercent > 0);
}
Check("stingers poison, fire burns and ichor lowers defense",
    ConversionRules.ShotFor(RangedStyle.Sting).Debuff == ShotDebuff.Poisoned
    && ConversionRules.ShotFor(RangedStyle.Fire).Debuff == ShotDebuff.OnFire
    && ConversionRules.ShotFor(RangedStyle.Ichor).Debuff == ShotDebuff.Ichor);
Check("magic bolts home and bones pierce",
    ConversionRules.ShotFor(RangedStyle.Magic).Homing && ConversionRules.ShotFor(RangedStyle.Bone).Pierce > 1);
Check("guns fire fastest for less damage per shot",
    ConversionRules.ShotFor(RangedStyle.Gun).CooldownTicks < ConversionRules.ShotFor(RangedStyle.Arrow).CooldownTicks
    && ConversionRules.ShotDamage(20, RangedStyle.Gun, EnemyRank.PreHardmode) == 17);
Check("shot damage never drops below one", ConversionRules.ShotDamage(0, RangedStyle.Gun, EnemyRank.PreHardmode) == ConversionRules.MinDamage);
Check("shot damage stays within the stage cap",
    ConversionRules.ShotDamage(ConversionRules.RankMaxDamage(EnemyRank.PreHardmode), RangedStyle.Magic, EnemyRank.PreHardmode) == ConversionRules.RankMaxDamage(EnemyRank.PreHardmode)
    && ConversionRules.ShotDamage(ConversionRules.RankMaxDamage(EnemyRank.Lunar), RangedStyle.Bone, EnemyRank.Lunar) == ConversionRules.RankMaxDamage(EnemyRank.Lunar));
Vec2 straight = ConversionRules.AimWithDrop(new Vec2(0f, 0f), new Vec2(100f, 0f), 10f, 0f);
Vec2 lobbed = ConversionRules.AimWithDrop(new Vec2(0f, 0f), new Vec2(100f, 0f), 10f, 0.2f);
Check("shots without gravity aim straight", Math.Abs(straight.Y) < 0.0001f);
Check("falling shots aim above the target", lobbed.Y < 0f && Math.Abs(lobbed.Length - 10f) < 0.001f);

// Hopping
Vec2 hop = ConversionRules.HopToward(new Vec2(0f, 0f), new Vec2(500f, 0f));
Check("hops toward a far goal at the hop speed cap", hop.X == ConversionRules.HopMaxSpeed && hop.Y == ConversionRules.HopVelocity);
Check("hops go higher when the goal is above", ConversionRules.HopToward(new Vec2(0f, 0f), new Vec2(-50f, -100f)).Y == ConversionRules.HighHopVelocity);
Check("hops move left toward a goal on the left", ConversionRules.HopToward(new Vec2(0f, 0f), new Vec2(-50f, 0f)).X < 0f);

// Ranged aiming and stand-off
Check("ranged stand off distance adds a wider gap",
    Math.Abs(ConversionRules.RangedStandOffDistance(40, 20) - (20f + 10f + ConversionRules.RangedStandOffPadding)) < 0.0001f);
Vec2 aimed = ConversionRules.AimVelocity(new Vec2(0f, 0f), new Vec2(30f, 40f), 5f);
Check("aim velocity points at the target at the given speed", Math.Abs(aimed.X - 3f) < 0.001f && Math.Abs(aimed.Y - 4f) < 0.001f);
Vec2 sameSpot = ConversionRules.AimVelocity(new Vec2(10f, 10f), new Vec2(10f, 10f), 5f);
Check("aim velocity from the same spot points right", sameSpot.X == 5f && sameSpot.Y == 0f);

// Saved minion records keep valid values
RosterEntry hornetEntry = new(EnemyRank.PreHardmode, MinionRole.Shooter, RangedStyle.Sting, true, 1);
MinionRecord dirtyRecord = new("Owner", -3, hornetEntry, 12f, 34f, 999, -5, 9999, 999, 3f, 2, 9999);
MinionRecord cleanRecord = ConversionRules.SanitizeRecord(dirtyRecord);
Check("saved minion record clamps stats to its rank and source", cleanRecord.SourceType == 0 && cleanRecord.Damage == ConversionRules.RankMaxDamage(EnemyRank.PreHardmode) && cleanRecord.LifeMax == ConversionRules.RankMaxLife(EnemyRank.PreHardmode) && cleanRecord.Life == 1);
Check("saved minion record clamps defense, body and knockback", cleanRecord.Defense == ConversionRules.MaxDefense && cleanRecord.KnockBackResist == 1f && cleanRecord.Width == ConversionRules.MinBodySize && cleanRecord.Height == ConversionRules.MaxBodyHeight);
Check("saved minion record keeps its roster entry", cleanRecord.Entry == hornetEntry);

// Attack cooldown and teleport rules
Check("ready to strike at zero cooldown", ConversionRules.ReadyToStrike(0));
Check("not ready to strike during cooldown", !ConversionRules.ReadyToStrike(1));
Check("cooldown ticks down", ConversionRules.TickCooldown(24) == 23);
int cooldown = ConversionRules.MeleeCooldownTicks(MinionRole.Brawler);
int blockedTicks = 0;
while (!ConversionRules.ReadyToStrike(cooldown))
{
    blockedTicks++;
    cooldown = ConversionRules.TickCooldown(cooldown);
}
Check("cooldown blocks exactly 24 ticks after a brawler strike", blockedTicks == 24 && cooldown == 0);
Check("flyers strike faster and guards and hoppers slower than brawlers",
    ConversionRules.MeleeCooldownTicks(MinionRole.Flyer) < 24
    && ConversionRules.MeleeCooldownTicks(MinionRole.Guard) > 24
    && ConversionRules.MeleeCooldownTicks(MinionRole.Hopper) > 24);
Check("cooldown never goes below zero", ConversionRules.TickCooldown(0) == 0 && ConversionRules.TickCooldown(-5) == 0);
Check("owner within teleport range is not teleported", !ConversionRules.ShouldTeleport(999f));
Check("owner beyond teleport range teleports minion", ConversionRules.ShouldTeleport(1001f));

// Flanking and failure messages
Check("minions alternate flank sides", ConversionRules.FlankDirection(0) == -1f && ConversionRules.FlankDirection(1) == 1f && ConversionRules.FlankDirection(2) == -1f);
Check("stand off distance adds half widths and padding",
    Math.Abs(ConversionRules.StandOffDistance(40, 20) - (20f + 10f + ConversionRules.StandOffPadding)) < 0.0001f);
Check("minion cap failure shows the max minions message",
    ConversionRules.FailureMessageKey(ConvertFailure.MinionCap) == "Mods.EnemyMinions.Messages.MaxMinions");
Check("boss, invulnerable and not hostile failures show cannot charm",
    ConversionRules.FailureMessageKey(ConvertFailure.Boss) == "Mods.EnemyMinions.Messages.CannotCharm"
    && ConversionRules.FailureMessageKey(ConvertFailure.Invulnerable) == "Mods.EnemyMinions.Messages.CannotCharm"
    && ConversionRules.FailureMessageKey(ConvertFailure.NotHostile) == "Mods.EnemyMinions.Messages.CannotCharm");
Check("no target and out of range failures show no target",
    ConversionRules.FailureMessageKey(ConvertFailure.NoTarget) == "Mods.EnemyMinions.Messages.NoTarget"
    && ConversionRules.FailureMessageKey(ConvertFailure.OutOfRange) == "Mods.EnemyMinions.Messages.NoTarget");

// Steering
var velocity = Vec2.Zero;
var position = new Vec2(0f, 0f);
var goal = new Vec2(200f, 0f);
bool exceedsSpeed = false;
bool startsSlow = false;
for (int tick = 0; tick < 100; tick++)
{
    velocity = ConversionRules.Approach(velocity, position, goal, ConversionRules.GroundMoveSpeed, ConversionRules.GroundAcceleration);
    if (tick == 0 && velocity.X < ConversionRules.GroundMoveSpeed && velocity.X > 0f)
        startsSlow = true;
    if (velocity.Length > ConversionRules.GroundMoveSpeed + 0.0005f)
        exceedsSpeed = true;
    position += velocity;
}
Check("steering ramps up from rest instead of jumping to top speed", startsSlow);
Check("steering never exceeds max speed", exceedsSpeed == false);
Check("steering reaches the target", Math.Abs(position.X - goal.X) < 1f && Math.Abs(velocity.X) < 0.001f);
Check("steering with invalid speed keeps velocity", ConversionRules.Approach(new Vec2(3f, 0f), Vec2.Zero, goal, 0f, 1f).X == 3f);
Check("steering from rest at target stays still", ConversionRules.Approach(Vec2.Zero, goal, goal, 5f, 0.3f).Length < 0.0001f);

var reverseVelocity = new Vec2(ConversionRules.GroundMoveSpeed, 0f);
reverseVelocity = ConversionRules.Approach(reverseVelocity, new Vec2(0f, 0f), new Vec2(-200f, 0f), ConversionRules.GroundMoveSpeed, 0.3f);
Check("steering toward the opposite direction slows by acceleration first", Math.Abs(reverseVelocity.X - (ConversionRules.GroundMoveSpeed - 0.3f)) < 0.0005f);

// Veterancy
Check("a fresh minion is a recruit", ConversionRules.RankForXp(0) == Veterancy.Recruit && ConversionRules.RankForXp(-40) == Veterancy.Recruit);
Check("ranks begin at their damage thresholds",
    ConversionRules.RankForXp(ConversionRules.VeteranXp - 1) == Veterancy.Recruit
    && ConversionRules.RankForXp(ConversionRules.VeteranXp) == Veterancy.Veteran
    && ConversionRules.RankForXp(ConversionRules.EliteXp) == Veterancy.Elite
    && ConversionRules.RankForXp(ConversionRules.ChampionXp - 1) == Veterancy.Elite
    && ConversionRules.RankForXp(ConversionRules.ChampionXp) == Veterancy.Champion
    && ConversionRules.RankForXp(int.MaxValue) == Veterancy.Champion);
Check("rank bonuses rise with rank",
    ConversionRules.VeterancyBonusPercent(Veterancy.Recruit) == 0
    && ConversionRules.VeterancyBonusPercent(Veterancy.Veteran) < ConversionRules.VeterancyBonusPercent(Veterancy.Elite)
    && ConversionRules.VeterancyBonusPercent(Veterancy.Elite) < ConversionRules.VeterancyBonusPercent(Veterancy.Champion));
Check("promotion scales a stat by the change in bonus",
    ConversionRules.PromoteStat(100, Veterancy.Recruit, Veterancy.Veteran) == 115
    && ConversionRules.PromoteStat(115, Veterancy.Veteran, Veterancy.Elite) == 135
    && ConversionRules.PromoteStat(100, Veterancy.Recruit, Veterancy.Champion) == 160);
Check("promotion step by step matches promotion in one go",
    ConversionRules.PromoteStat(ConversionRules.PromoteStat(200, Veterancy.Recruit, Veterancy.Veteran), Veterancy.Veteran, Veterancy.Elite)
        == ConversionRules.PromoteStat(200, Veterancy.Recruit, Veterancy.Elite));
Check("xp gain is bounded", ConversionRules.XpGain(-5) == 0 && ConversionRules.XpGain(40) == 40 && ConversionRules.XpGain(1000000) == ConversionRules.MaxXpGrant);
Check("a shot matches its live source minion", ConversionRules.IsSameSourceMinion(4, 9, 4, 9, true, true));
Check("a shot does not match a reused slot, another identity, or an inactive minion",
    !ConversionRules.IsSameSourceMinion(4, 9, 4, 10, true, true)
    && !ConversionRules.IsSameSourceMinion(4, 9, 5, 9, true, true)
    && !ConversionRules.IsSameSourceMinion(4, 9, 4, 9, false, true)
    && !ConversionRules.IsSameSourceMinion(4, 9, 4, 9, true, false)
    && !ConversionRules.IsSameSourceMinion(-1, 0, 4, 9, true, true)
    && !ConversionRules.IsSameSourceMinion(4, 0, 4, 0, true, true));
MinionRecord champion = new("Owner", 3, walker, 0f, 0f, 60, 300, 600, 0, 0.5f, 24, 24, ConversionRules.ChampionXp);
MinionRecord championClean = ConversionRules.SanitizeRecord(champion);
Check("a champion record keeps stats above the stage cap and its xp",
    championClean.Damage == 60 && championClean.LifeMax == 600 && championClean.Xp == ConversionRules.ChampionXp);
MinionRecord recruitOver = ConversionRules.SanitizeRecord(champion with { Xp = 0 });
Check("a recruit record is still clamped to the stage cap",
    recruitOver.Damage == ConversionRules.RankMaxDamage(EnemyRank.PreHardmode) && recruitOver.LifeMax == ConversionRules.RankMaxLife(EnemyRank.PreHardmode));
Check("saved xp is clamped", ConversionRules.SanitizeRecord(champion with { Xp = -9 }).Xp == 0 && ConversionRules.SanitizeRecord(champion with { Xp = int.MaxValue }).Xp == ConversionRules.MaxXp);
Check("a champion shot may exceed the stage cap, a recruit shot may not",
    ConversionRules.ShotDamage(60, RangedStyle.Gun, EnemyRank.PreHardmode, Veterancy.Champion) > ConversionRules.ShotDamage(60, RangedStyle.Gun, EnemyRank.PreHardmode));

// Rally standard
Check("rallied minions look for enemies only near the banner",
    ConversionRules.RallyAttackRangePixels(MinionRole.Brawler, 120) == ConversionRules.RallyRadiusTiles * ConversionRules.TilePixels
    && ConversionRules.RallyAttackRangePixels(MinionRole.Brawler, 10) == 10 * ConversionRules.TilePixels
    && ConversionRules.RallyAttackRangePixels(MinionRole.Guard, 120) == ConversionRules.GuardRadiusTiles * ConversionRules.TilePixels);
Check("a banner can be planted within reach only",
    ConversionRules.RallyPlantAllowed(0f)
    && ConversionRules.RallyPlantAllowed(ConversionRules.RallyReachTiles * ConversionRules.TilePixels)
    && !ConversionRules.RallyPlantAllowed(ConversionRules.RallyReachTiles * ConversionRules.TilePixels + 1f)
    && !ConversionRules.RallyPlantAllowed(-1f));
var offsets = new HashSet<float>();
for (int i = 0; i < 8; i++)
    offsets.Add(ConversionRules.RallyOffset(i));
Check("eight rallied minions take eight distinct spots, none on the banner", offsets.Count == 8 && !offsets.Contains(0f));
Check("rally spots stay beside the banner", ConversionRules.RallyOffset(-3) != 0f && Math.Abs(ConversionRules.RallyOffset(1000)) <= ConversionRules.RallySpreadPixels * ConversionRules.RallySpreadSlots);

Console.WriteLine($"{passed} passed, {failures} failed");
return failures == 0 ? 0 : 1;
