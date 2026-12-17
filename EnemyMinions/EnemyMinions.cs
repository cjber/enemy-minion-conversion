using System.IO;
using EnemyMinions.Common;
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
        if (Main.netMode != NetmodeID.Server)
            return;
        int playerIndex = reader.ReadByte();
        byte tierByte = 0;
        if (type == PacketType.Charm && reader.BaseStream.Position < reader.BaseStream.Length)
            tierByte = reader.ReadByte();
        if (playerIndex < 0 || playerIndex >= Main.maxPlayers || playerIndex != whoAmI)
            return;
        Player player = Main.player[playerIndex];
        if (!player.active || player.dead)
            return;

        if (type == PacketType.Charm)
        {
            CharmTier tier = ConversionRules.NormalizeTier(tierByte);
            if (ConversionSystem.ConvertWithCharm(player, tier, out TargetChoice failure) == 0)
                ConversionSystem.SendFailure(playerIndex, failure);
        }
        else if (type == PacketType.Dismiss)
        {
            ConversionSystem.DismissAll(player);
        }
    }
}
