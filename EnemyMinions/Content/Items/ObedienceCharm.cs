using EnemyMinions.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

public class ObedienceCharm : CharmItem
{
    public override CharmTier Tier => CharmTier.Basic;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.Wood, 10)
            .AddIngredient(ItemID.Gel, 5)
            .AddIngredient(ItemID.Cobweb, 3)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
