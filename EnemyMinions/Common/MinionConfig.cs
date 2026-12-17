using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EnemyMinions.Common;

/// <summary>
/// Which charm, if any, can charm enemies added by other mods. Each value after Never is one
/// more than the EnemyRank whose charm tier it names.
/// </summary>
public enum ModdedEnemyCharm
{
    Never = 0,
    Basic = 1,
    Greater = 2,
    Master = 3,
    Celestial = 4,
}

public class MinionConfig : ModConfig
{
    public static MinionConfig Instance => ModContent.GetInstance<MinionConfig>();

    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Range(ConversionRules.MinMaxMinions, ConversionRules.MaxMaxMinions)]
    [Increment(1)]
    [Slider]
    [DefaultValue(ConversionRules.DefaultMaxMinions)]
    public int MaxMinions { get; set; } = ConversionRules.DefaultMaxMinions;

    [Range(ConversionRules.MinRangeTiles, ConversionRules.MaxRangeTiles)]
    [Increment(5)]
    [Slider]
    [DefaultValue(ConversionRules.DefaultRangeTiles)]
    public int ConversionRangeTiles { get; set; } = ConversionRules.DefaultRangeTiles;

    [Range(ConversionRules.MinDamagePercent, ConversionRules.MaxDamagePercent)]
    [Increment(5)]
    [Slider]
    [DefaultValue(ConversionRules.DefaultDamagePercent)]
    public int MinionDamagePercent { get; set; } = ConversionRules.DefaultDamagePercent;

    [Range(ConversionRules.MinHealthPercent, ConversionRules.MaxHealthPercent)]
    [Increment(5)]
    [Slider]
    [DefaultValue(ConversionRules.DefaultHealthPercent)]
    public int MinionHealthPercent { get; set; } = ConversionRules.DefaultHealthPercent;

    [Range(ConversionRules.MinAggroRangeTiles, ConversionRules.MaxAggroRangeTiles)]
    [Increment(5)]
    [Slider]
    [DefaultValue(ConversionRules.DefaultAggroRangeTiles)]
    public int AggroRangeTiles { get; set; } = ConversionRules.DefaultAggroRangeTiles;

    [DefaultValue(true)]
    public bool RequireStrongerCharms { get; set; } = true;

    [DefaultValue(true)]
    public bool LargeEnemiesTakeMoreSlots { get; set; } = true;

    [DrawTicks]
    [DefaultValue(ModdedEnemyCharm.Greater)]
    public ModdedEnemyCharm ModdedEnemies { get; set; } = ModdedEnemyCharm.Greater;

    [DefaultValue(true)]
    public bool AttackBosses { get; set; } = true;

    [DefaultValue(true)]
    public bool MinionsTakeDamage { get; set; } = true;

    [DefaultValue(true)]
    public bool KeepMinionsOnSave { get; set; } = true;
}
