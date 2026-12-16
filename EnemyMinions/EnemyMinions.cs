using System.IO;
using EnemyMinions.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions;

public sealed class EnemyMinions : Mod
{
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        PacketType type = (PacketType)reader.ReadByte();
        if (type == PacketType.CharmFailed)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                ConversionSystem.ShowFailure((ConvertFailure)reader.ReadByte());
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
        if (Main.netMode != NetmodeID.Server)
            return;
        int playerIndex = reader.ReadByte();
        if (playerIndex < 0 || playerIndex >= Main.maxPlayers || playerIndex != whoAmI)
            return;
        Player player = Main.player[playerIndex];
        if (!player.active || player.dead)
            return;

        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        int rangeTiles = ConversionRules.NormalizeRangeTiles(config.ConversionRangeTiles);
        int maxMinions = ConversionRules.NormalizeMaxMinions(config.MaxMinions);
        if (type == PacketType.Charm)
        {
            if (!ConversionSystem.TryConvertNearest(player, rangeTiles, maxMinions, out ConvertFailure failure))
                ConversionSystem.SendFailure(playerIndex, failure);
        }
        else if (type == PacketType.Dismiss)
        {
            ConversionSystem.DismissAll(player);
        }
    }
}
