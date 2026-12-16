using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace EnemyMinions.Common;

public class MinionConfig : ModConfig
{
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
}
