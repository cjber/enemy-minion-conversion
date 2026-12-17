using EnemyMinions.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

public class MasterObedienceCharm : CharmItem
{
    public override CharmTier Tier => CharmTier.Master;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<GreaterObedienceCharm>(), 1)
            .AddIngredient(ItemID.HallowedBar, 12)
            .AddIngredient(ItemID.CrystalShard, 8)
            .AddRecipeGroup(global::EnemyMinions.EnemyMinions.EvilSoulGroupName, 5)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
