using System.Collections.Generic;
using EnemyMinions.Common;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

public class ObedienceCharm : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useAnimation = 20;
        Item.useTime = 20;
        Item.autoReuse = true;
        Item.useTurn = false;
        Item.UseSound = SoundID.Item4;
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

        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        int rangeTiles = ConversionRules.NormalizeRangeTiles(config.ConversionRangeTiles);
        int maxMinions = ConversionRules.NormalizeMaxMinions(config.MaxMinions);

        if (player.altFunctionUse == 2)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                int active = ConversionSystem.CountMinions(player.whoAmI);
                if (active == 0)
                {
                    Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.NoMinions"), 200, 200, 200);
                }
                else
                {
                    Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.Dismissed"), 120, 235, 255);
                    SendPacket(PacketType.Dismiss, player);
                }
                return true;
            }

            int dismissed = ConversionSystem.DismissAll(player);
            if (dismissed == 0)
                Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.NoMinions"), 200, 200, 200);
            else
                Main.NewText(Language.GetTextValue("Mods.EnemyMinions.Messages.Dismissed"), 120, 235, 255);
            return true;
        }

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            TargetChoice choice = ConversionSystem.FindCharmTarget(player, rangeTiles, maxMinions);
            if (choice.Failure != ConvertFailure.None || choice.Index < 0)
            {
                ShowFailure(choice.Failure);
                return true;
            }
            ConversionSystem.PlayCharmEffect(Main.npc[choice.Index].Center);
            SendPacket(PacketType.Charm, player);
            return true;
        }

        if (!ConversionSystem.TryConvertNearest(player, rangeTiles, maxMinions, out ConvertFailure failure))
            ShowFailure(failure);
        return true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Wood, 10)
            .AddIngredient(ItemID.Gel, 5)
            .AddTile(TileID.WorkBenches)
            .Register();
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        int range = ConversionRules.NormalizeRangeTiles(config.ConversionRangeTiles);
        int max = ConversionRules.NormalizeMaxMinions(config.MaxMinions);
        int active = ConversionSystem.CountMinions(Main.myPlayer);
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsRange", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Range", range)));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsActive", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Active", active, max)));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsDismiss", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Dismiss")));
    }

    void SendPacket(PacketType type, Player player)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)type);
        packet.Write((byte)player.whoAmI);
        packet.Send();
    }

    static void ShowFailure(ConvertFailure failure)
    {
        int max = ConversionRules.NormalizeMaxMinions(ModContent.GetInstance<MinionConfig>().MaxMinions);
        string text = failure switch
        {
            ConvertFailure.MinionCap => Language.GetTextValue("Mods.EnemyMinions.Messages.MaxMinions", max),
            ConvertFailure.Boss or ConvertFailure.Invulnerable => Language.GetTextValue("Mods.EnemyMinions.Messages.CannotCharm"),
            _ => Language.GetTextValue("Mods.EnemyMinions.Messages.NoTarget"),
        };
        Main.NewText(text, 255, 220, 120);
    }
}
