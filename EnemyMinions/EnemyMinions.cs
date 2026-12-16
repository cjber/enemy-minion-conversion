using System.IO;
using EnemyMinions.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions;

public sealed class EnemyMinions : Mod
{
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        if (Main.netMode != NetmodeID.Server)
            return;
        PacketType type = (PacketType)reader.ReadByte();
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
            ConversionSystem.TryConvertNearest(player, rangeTiles, maxMinions, out _);
        else if (type == PacketType.Dismiss)
            ConversionSystem.DismissAll(player);
    }
}
