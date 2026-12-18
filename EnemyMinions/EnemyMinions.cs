using System.IO;
using EnemyMinions.Common;
using EnemyMinions.Content.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions;

public sealed class EnemyMinions : Mod
{
    public const string EvilSoulGroupName = "EnemyMinions:EvilSouls";
    public static int EvilSoulGroupId { get; set; }

    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        PacketType type = (PacketType)reader.ReadByte();
        if (type == PacketType.CharmFailed)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ConvertFailure failure = (ConvertFailure)reader.ReadByte();
                int requiredTier = reader.ReadByte();
                ConversionSystem.ShowFailure(new TargetChoice(-1, failure, requiredTier));
            }
            return;
        }
        if (type == PacketType.CharmEffect || type == PacketType.DismissEffect)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                Vector2 center = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                if (type == PacketType.CharmEffect)
                    ConversionSystem.PlayCharmEffect(center);
                else
                    ConversionSystem.PlayDismissEffect(center);
            }
            return;
        }
        if (type == PacketType.PromotionEffect)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                Vector2 center = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                ConversionSystem.PlayPromotionEffect(center, ConversionRules.NormalizeVeterancy(reader.ReadByte()));
            }
            return;
        }
        if (Main.netMode != NetmodeID.Server)
            return;
        int playerIndex = reader.ReadByte();
        if (playerIndex < 0 || playerIndex >= Main.maxPlayers || playerIndex != whoAmI)
            return;
        Player player = Main.player[playerIndex];
        if (!player.active || player.dead)
            return;

        if (type == PacketType.Charm)
        {
            // The server reads the tier from the charm the player holds, never from the packet.
            if (player.HeldItem.ModItem is not CharmItem charm)
                return;
            if (ConversionSystem.ConvertWithCharm(player, charm.Tier, out TargetChoice failure) == 0)
                ConversionSystem.SendFailure(playerIndex, failure);
        }
        else if (type == PacketType.Dismiss)
        {
            ConversionSystem.DismissAll(player);
        }
        else if (type == PacketType.Rally)
        {
            Vector2 point = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            if (player.HeldItem.ModItem is RallyStandard)
                ConversionSystem.PlantBanner(player, point);
        }
        else if (type == PacketType.Recall)
        {
            ConversionSystem.RecallBanner(player);
        }
        else if (type == PacketType.Xp)
        {
            int minionIndex = reader.ReadInt16();
            int damage = reader.ReadInt16();
            ConversionSystem.GrantXp(minionIndex, damage, playerIndex);
        }
    }
}
