using System.Collections.Generic;
using EnemyMinions.Common;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Items;

/// <summary>
/// Shared behaviour for the three Obedience Charm tiers: left-click charms nearby enemies,
/// right-click dismisses every converted minion the player owns.
/// </summary>
public abstract class CharmItem : ModItem
{
    public abstract CharmTier Tier { get; }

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
        Item.rare = Tier switch
        {
            CharmTier.Master => ItemRarityID.LightPurple,
            CharmTier.Greater => ItemRarityID.LightRed,
            _ => ItemRarityID.Green,
        };
        Item.value = Tier switch
        {
            CharmTier.Master => Item.sellPrice(gold: 4),
            CharmTier.Greater => Item.sellPrice(gold: 1),
            _ => Item.sellPrice(silver: 50),
        };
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

        CharmTier tier = Tier;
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
                    SendPacket(PacketType.Dismiss, player, 0);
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
            if (!ConversionSystem.CanCharmAny(player, tier, out ConvertFailure choiceFailure))
            {
                ConversionSystem.ShowFailure(choiceFailure);
                return true;
            }
            SendPacket(PacketType.Charm, player, (byte)tier);
            return true;
        }

        if (ConversionSystem.ConvertWithCharm(player, tier, out ConvertFailure failure) == 0)
            ConversionSystem.ShowFailure(failure);
        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        CharmTier tier = Tier;
        int range = ConversionRules.EffectiveRangeTiles(config.ConversionRangeTiles, tier);
        int max = ConversionRules.EffectiveMaxMinions(config.MaxMinions, tier);
        int active = ConversionSystem.CountMinions(Main.myPlayer);
        if (tier == CharmTier.Greater)
            tooltips.Add(new TooltipLine(Mod, "EnemyMinionsTier", Language.GetTextValue("Mods.EnemyMinions.Tooltips.BonusGreater")));
        else if (tier == CharmTier.Master)
            tooltips.Add(new TooltipLine(Mod, "EnemyMinionsTier", Language.GetTextValue("Mods.EnemyMinions.Tooltips.BonusMaster")));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsRange", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Range", range)));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsActive", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Active", active, max)));
        tooltips.Add(new TooltipLine(Mod, "EnemyMinionsDismiss", Language.GetTextValue("Mods.EnemyMinions.Tooltips.Dismiss")));
    }

    void SendPacket(PacketType type, Player player, byte tier)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)type);
        packet.Write((byte)player.whoAmI);
        if (type == PacketType.Charm)
            packet.Write(tier);
        packet.Send();
    }
}
