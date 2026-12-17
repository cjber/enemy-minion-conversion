using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EnemyMinions.Common;

public class EnemyMinionsRecipeSystem : ModSystem
{
    public override void AddRecipeGroups()
    {
        RecipeGroup group = new(
            () => Language.GetTextValue("Mods.EnemyMinions.RecipeGroups.EvilSouls"),
            ItemID.SoulofNight,
            ItemID.SoulofLight);
        global::EnemyMinions.EnemyMinions.EvilSoulGroupId = RecipeGroup.RegisterGroup(global::EnemyMinions.EnemyMinions.EvilSoulGroupName, group);
    }
}
