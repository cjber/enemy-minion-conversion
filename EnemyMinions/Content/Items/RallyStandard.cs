using System.Collections.Generic;
using EnemyMinions.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

/// <summary>
/// Left-click plants a banner at the cursor and every minion you own holds that spot, fighting enemies
/// near it instead of following you. Right-click recalls them. One banner per player.
/// </summary>
public class RallyStandard : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useAnimation = 20;
        Item.useTime = 20;
        Item.UseSound = SoundID.Item37;
        Item.maxStack = 1;
        Item.rare = ItemRarityID.Green;
        Item.value = Item.sellPrice(silver: 50);
        Item.noMelee = true;
        Item.damage = 0;
    }

    public override bool AltFunctionUse(Player player) => true;

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
            return false;
        if (!player.ItemAnimationJustStarted)
            return true;

        bool recall = player.altFunctionUse == 2;
        Vector2 point = Main.MouseWorld;
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            if (!recall && !ConversionRules.RallyPlantAllowed(Vector2.Distance(player.Center, point)))
            {
                Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.RallyTooFar"), 255, 220, 120);
                return true;
            }
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)(recall ? PacketType.Recall : PacketType.Rally));
            packet.Write((byte)player.whoAmI);
            if (!recall)
            {
                packet.Write(point.X);
                packet.Write(point.Y);
            }
            packet.Send();
            Main.NewText(Language.GetTextValue(recall ? "Mods.EnemyMinions.Messages.Recalled" : "Mods.EnemyMinions.Messages.Rallied"), 120, 235, 255);
            return true;
        }

        if (recall)
        {
            bool had = ConversionSystem.RecallBanner(player);
            Main.NewText(Language.GetTextValue(had ? "Mods.EnemyMinions.Messages.Recalled" : "Mods.EnemyMinions.Messages.NoBanner"), 120, 235, 255);
        }
        else if (ConversionSystem.PlantBanner(player, point))
        {
            Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.Rallied"), 120, 235, 255);
        }
        else
        {
            Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.RallyTooFar"), 255, 220, 120);
        }
        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsRally", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Rally", ConversionRules.RallyRadiusTiles)));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsRecall", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Recall")));
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.Wood, 8)
            .AddIngredient(ItemID.Silk, 6)
            .AddRecipeGroup(RecipeGroupID.IronBar, 3)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
