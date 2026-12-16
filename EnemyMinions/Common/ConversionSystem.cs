using System;
using EnemyMinions.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Common;

public enum PacketType : byte
{
    Charm = 1,
    Dismiss = 2,
}

public static class ConversionSystem
{
    public static int CountMinions(int ownerIndex)
    {
        if (Main.npc == null)
            return 0;
        int count = 0;
        int minionType = ModContent.NPCType<ConvertedMinion>();
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != minionType)
                continue;
            if (npc.ModNPC is ConvertedMinion minion && minion.OwnerIndex == ownerIndex)
                count++;
        }
        return count;
    }

    public static TargetSnapshot Snapshot(NPC npc, Vector2 referenceCenter)
    {
        bool critter = NPCID.Sets.CountsAsCritter[npc.type]
            || npc.lifeMax <= 5
            || npc.type == NPCID.TargetDummy
            || !npc.chaseable;
        return new TargetSnapshot(
            npc.active && npc.life > 0,
            npc.friendly,
            npc.townNPC,
            npc.boss,
            npc.immortal,
            npc.dontTakeDamage,
            critter,
            Vector2.Distance(npc.Center, referenceCenter));
    }

    public static TargetChoice FindCharmTarget(Player player, int rangeTiles, int maxMinions)
    {
        float range = ConversionRules.RangePixels(rangeTiles);
        int minions = CountMinions(player.whoAmI);
        int count = Math.Min(Main.maxNPCs, Main.npc.Length);
        TargetSnapshot[] snapshots = new TargetSnapshot[count];
        for (int i = 0; i < count; i++)
            snapshots[i] = Snapshot(Main.npc[i], player.Center);
        return ConversionRules.ChooseConvertTarget(snapshots, minions, maxMinions, range);
    }

    public static bool TryConvertNearest(Player player, int rangeTiles, int maxMinions, out ConvertFailure failure)
    {
        TargetChoice choice = FindCharmTarget(player, rangeTiles, maxMinions);
        failure = choice.Failure;
        if (choice.Failure != ConvertFailure.None || choice.Index < 0 || choice.Index >= Main.maxNPCs)
            return false;

        NPC target = Main.npc[choice.Index];
        if (!target.active || target.life <= 0)
            return false;

        bool flying = target.noGravity
            || target.aiStyle == NPCAIStyleID.Flying
            || target.aiStyle == NPCAIStyleID.FlyingFish;
        var source = new EnemySnapshot(
            target.lifeMax,
            target.damage,
            target.defense,
            target.knockBackResist,
            target.width,
            target.height,
            flying);
        MinionStats stats = ConversionRules.ComputeStats(source);
        Vector2 center = target.Center;
        int sourceType = target.type;
        int targetIndex = target.whoAmI;

        // Remove the hostile enemy without loot, kill credit, or death effects.
        target.active = false;
        target.life = 0;
        if (Main.netMode != NetmodeID.MultiplayerClient)
            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, targetIndex);

        int minionIndex = NPC.NewNPC(new EntitySource_Parent(player), (int)center.X, (int)(center.Y + stats.Height / 2f), ModContent.NPCType<ConvertedMinion>());
        if (minionIndex < 0 || minionIndex >= Main.maxNPCs)
            return false;
        NPC minionNpc = Main.npc[minionIndex];
        if (minionNpc.ModNPC is not ConvertedMinion minion)
            return false;

        minion.Setup(player.whoAmI, sourceType, stats);
        minionNpc.netUpdate = true;
        PlayCharmEffect(center);
        failure = ConvertFailure.None;
        return true;
    }

    public static int DismissAll(Player player)
    {
        if (Main.npc == null)
            return 0;
        int dismissed = 0;
        int minionType = ModContent.NPCType<ConvertedMinion>();
        for (int i = 0; i < Main.maxNPCs && i < Main.npc.Length; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active || npc.type != minionType)
                continue;
            if (npc.ModNPC is not ConvertedMinion minion || minion.OwnerIndex != player.whoAmI)
                continue;
            Vector2 center = npc.Center;
            npc.active = false;
            npc.life = 0;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, i);
            PlayDismissEffect(center);
            dismissed++;
        }
        return dismissed;
    }

    public static void PlayCharmEffect(Vector2 center)
    {
        SoundEngine.PlaySound(SoundID.Item4, center);
        for (int i = 0; i < 28; i++)
        {
            float angle = i / 28f * MathHelper.TwoPi;
            float radius = 10f + i % 4 * 9f;
            Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            Dust dust = Dust.NewDustPerfect(center + direction * radius, DustID.Torch, direction * 1.4f, 0, default, 1.25f);
            dust.noGravity = true;
        }
    }

    public static void PlayDismissEffect(Vector2 center)
    {
        SoundEngine.PlaySound(SoundID.Item8, center);
        for (int i = 0; i < 16; i++)
        {
            float angle = i / 16f * MathHelper.TwoPi;
            Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            Dust dust = Dust.NewDustPerfect(center + direction * 8f, DustID.Smoke, direction * 1.1f, 0, default, 1.1f);
            dust.noGravity = true;
        }
    }
}
