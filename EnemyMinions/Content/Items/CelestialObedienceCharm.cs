using EnemyMinions.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

public class CelestialObedienceCharm : CharmItem
{
    public override CharmTier Tier => CharmTier.Celestial;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<MasterObedienceCharm>(), 1)
            .AddIngredient(ItemID.LunarBar, 10)
            .AddIngredient(ItemID.FragmentSolar, 4)
            .AddIngredient(ItemID.FragmentVortex, 4)
            .AddIngredient(ItemID.FragmentNebula, 4)
            .AddIngredient(ItemID.FragmentStardust, 4)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
