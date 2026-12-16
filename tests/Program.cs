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
    float distance = 100f) =>
    new(active, friendly, town, boss, invulnerable, dontTakeDamage, critter, distance);

// Config clamping and range
Check("default max minions is 3", ConversionRules.DefaultMaxMinions == 3);
Check("max minions clamps low", ConversionRules.NormalizeMaxMinions(0) == ConversionRules.MinMaxMinions);
Check("max minions clamps high", ConversionRules.NormalizeMaxMinions(99) == ConversionRules.MaxMaxMinions);
Check("max minions keeps valid value", ConversionRules.NormalizeMaxMinions(5) == 5);
Check("range clamps low", ConversionRules.NormalizeRangeTiles(1) == ConversionRules.MinRangeTiles);
Check("range clamps high", ConversionRules.NormalizeRangeTiles(500) == ConversionRules.MaxRangeTiles);
Check("range tiles convert to pixels", ConversionRules.RangePixels(45) == 45 * 16);
Check("range uses clamped tiles", ConversionRules.RangePixels(1) == ConversionRules.MinRangeTiles * 16);

// Target validation
Check("ordinary enemy in range can be charmed",
    ConversionRules.ValidateTarget(Target(), 0, 3, 720f) == ConvertFailure.None);
Check("inactive target gives no target",
    ConversionRules.ValidateTarget(Target(active: false), 0, 3, 720f) == ConvertFailure.NoTarget);
Check("friendly NPC is not hostile",
    ConversionRules.ValidateTarget(Target(friendly: true), 0, 3, 720f) == ConvertFailure.NotHostile);
Check("town NPC is not hostile",
    ConversionRules.ValidateTarget(Target(town: true), 0, 3, 720f) == ConvertFailure.NotHostile);
Check("critter is not hostile",
    ConversionRules.ValidateTarget(Target(critter: true), 0, 3, 720f) == ConvertFailure.NotHostile);
Check("boss cannot be charmed",
    ConversionRules.ValidateTarget(Target(boss: true), 0, 3, 720f) == ConvertFailure.Boss);
Check("invulnerable enemy cannot be charmed",
    ConversionRules.ValidateTarget(Target(invulnerable: true), 0, 3, 720f) == ConvertFailure.Invulnerable);
Check("target that takes no damage cannot be charmed",
    ConversionRules.ValidateTarget(Target(dontTakeDamage: true), 0, 3, 720f) == ConvertFailure.Invulnerable);
Check("target beyond range is out of range",
    ConversionRules.ValidateTarget(Target(distance: 721f), 0, 3, 720f) == ConvertFailure.OutOfRange);
Check("target exactly at range is allowed",
    ConversionRules.ValidateTarget(Target(distance: 720f), 0, 3, 720f) == ConvertFailure.None);
Check("target at minion cap is refused",
    ConversionRules.ValidateTarget(Target(), 3, 3, 720f) == ConvertFailure.MinionCap);
Check("one below cap is allowed",
    ConversionRules.ValidateTarget(Target(), 2, 3, 720f) == ConvertFailure.None);

// Nearest-target choice
var targets = new List<TargetSnapshot>
{
    Target(distance: 300f, friendly: true),
    Target(distance: 250f),
    Target(distance: 90f),
};
TargetChoice near = ConversionRules.ChooseConvertTarget(targets, 0, 3, 720f);
Check("nearest convertible enemy is chosen", near.Index == 2 && near.Failure == ConvertFailure.None);

var bossBehind = new List<TargetSnapshot>
{
    Target(distance: 50f, boss: true),
    Target(distance: 200f),
};
TargetChoice skipBoss = ConversionRules.ChooseConvertTarget(bossBehind, 0, 3, 720f);
Check("a boss in front does not block charming a zombie behind it", skipBoss.Index == 1 && skipBoss.Failure == ConvertFailure.None);

var onlyBoss = new List<TargetSnapshot> { Target(distance: 50f, boss: true) };
TargetChoice bossOnly = ConversionRules.ChooseConvertTarget(onlyBoss, 0, 3, 720f);
Check("only a boss reports boss failure", bossOnly.Index == -1 && bossOnly.Failure == ConvertFailure.Boss);

var outOfRange = new List<TargetSnapshot> { Target(distance: 800f) };
TargetChoice farAway = ConversionRules.ChooseConvertTarget(outOfRange, 0, 3, 720f);
Check("enemy outside range reports out of range", farAway.Index == -1 && farAway.Failure == ConvertFailure.OutOfRange);

var full = new List<TargetSnapshot> { Target(distance: 100f) };
TargetChoice capped = ConversionRules.ChooseConvertTarget(full, 3, 3, 720f);
Check("full minion slots report minion cap", capped.Index == -1 && capped.Failure == ConvertFailure.MinionCap);

var empty = new List<TargetSnapshot> { Target(active: false), Target(distance: 500f, friendly: true) };
TargetChoice none = ConversionRules.ChooseConvertTarget(empty, 0, 3, 720f);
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
    ConversionRules.PickAttackTarget(attackTargets, ConversionRules.AggroRangePixels) == 1);
Check("attack selection ignores targets beyond aggro range",
    ConversionRules.PickAttackTarget(new List<TargetSnapshot> { Target(distance: 700f) }, 640f) == -1);
Check("attack selection works with null", ConversionRules.PickAttackTarget(null, 640f) == -1);

// Enemy stats to minion stats
MinionStats zombie = ConversionRules.ComputeStats(new EnemySnapshot(45, 20, 5, 0.5f, 18, 40, false));
Check("zombie minion damage is 60 percent of enemy damage", zombie.Damage == 12);
Check("zombie minion health is 80 percent of enemy health", zombie.MaxLife == 36);
Check("zombie minion keeps defense", zombie.Defense == 5);
Check("zombie minion keeps knockback resist", Math.Abs(zombie.KnockBackResist - 0.5f) < 0.0001f);
Check("zombie minion keeps body size", zombie.Width == 18 && zombie.Height == 40);
Check("zombie minion walks", !zombie.Flying);

MinionStats demonEye = ConversionRules.ComputeStats(new EnemySnapshot(60, 18, 0, 0.8f, 30, 30, true));
Check("demon eye minion damage rounds away from zero", demonEye.Damage == 11);
Check("demon eye minion health is 48", demonEye.MaxLife == 48);
Check("demon eye minion flies", demonEye.Flying);

MinionStats tiny = ConversionRules.ComputeStats(new EnemySnapshot(5, 1, -10, 2f, 4, 4, false));
Check("weak enemy minion damage has floor 1", tiny.Damage == ConversionRules.MinDamage);
Check("weak enemy minion life has floor 20", tiny.MaxLife == ConversionRules.MinLife);
Check("negative defense clamps to zero", tiny.Defense == 0);
Check("knockback resist clamps high", tiny.KnockBackResist == 1f);
Check("body size clamps low", tiny.Width == ConversionRules.MinBodySize && tiny.Height == ConversionRules.MinBodySize);

MinionStats giant = ConversionRules.ComputeStats(new EnemySnapshot(5000, 999, 120, -1f, 400, 400, false));
Check("huge enemy minion damage clamps at 120", giant.Damage == ConversionRules.MaxDamage);
Check("huge enemy minion life clamps at 600", giant.MaxLife == ConversionRules.MaxLife);
Check("huge enemy minion defense clamps at 50", giant.Defense == ConversionRules.MaxDefense);
Check("negative knockback resist clamps to zero", giant.KnockBackResist == 0f);
Check("body size clamps high", giant.Width == ConversionRules.MaxBodyWidth && giant.Height == ConversionRules.MaxBodyHeight);

// Attack cooldown and teleport rules
Check("ready to strike at zero cooldown", ConversionRules.ReadyToStrike(0));
Check("not ready to strike during cooldown", !ConversionRules.ReadyToStrike(1));
Check("cooldown ticks down", ConversionRules.TickCooldown(24) == 23);
int cooldown = ConversionRules.AttackCooldownTicks;
int blockedTicks = 0;
while (!ConversionRules.ReadyToStrike(cooldown))
{
    blockedTicks++;
    cooldown = ConversionRules.TickCooldown(cooldown);
}
Check("cooldown blocks exactly 24 ticks after a strike", blockedTicks == ConversionRules.AttackCooldownTicks && cooldown == 0);
Check("cooldown never goes below zero", ConversionRules.TickCooldown(0) == 0 && ConversionRules.TickCooldown(-5) == 0);
Check("owner within teleport range is not teleported", !ConversionRules.ShouldTeleport(999f));
Check("owner beyond teleport range teleports minion", ConversionRules.ShouldTeleport(1001f));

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

Console.WriteLine($"{passed} passed, {failures} failed");
return failures == 0 ? 0 : 1;
