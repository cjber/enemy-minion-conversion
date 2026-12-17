using EnemyMinions.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

public class GreaterObedienceCharm : CharmItem
{
    public override CharmTier Tier => CharmTier.Greater;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<ObedienceCharm>(), 1)
            .AddIngredient(ItemID.Bone, 10)
            .AddIngredient(ItemID.Silk, 5)
            .AddIngredient(ItemID.FallenStar, 3)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
