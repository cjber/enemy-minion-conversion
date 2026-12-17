using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EnemyMinions.Common;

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
    public bool AttackBosses { get; set; } = true;

    [DefaultValue(true)]
    public bool MinionsTakeDamage { get; set; } = true;

    [DefaultValue(true)]
    public bool KeepMinionsOnSave { get; set; } = true;
}
