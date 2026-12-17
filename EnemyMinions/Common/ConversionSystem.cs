using System;
using EnemyMinions.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EnemyMinions.Common;

public enum PacketType : byte
{
    Charm = 1,
    Dismiss = 2,
    CharmFailed = 3,
    CharmEffect = 4,
    DismissEffect = 5,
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

    public static TargetChoice FindCharmTarget(Player player, CharmTier tier)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float range = ConversionRules.EffectiveRangePixels(config.ConversionRangeTiles, tier);
        int maxMinions = ConversionRules.EffectiveMaxMinions(config.MaxMinions, tier);
        return FindCharmTarget(player, range, maxMinions);
    }

    static TargetChoice FindCharmTarget(Player player, float rangePixels, int maxMinions)
    {
        int minions = CountMinions(player.whoAmI);
        int count = Math.Min(Main.maxNPCs, Main.npc.Length);
        TargetSnapshot[] snapshots = new TargetSnapshot[count];
        for (int i = 0; i < count; i++)
            snapshots[i] = Snapshot(Main.npc[i], player.Center);
        return ConversionRules.ChooseConvertTarget(snapshots, minions, maxMinions, rangePixels);
    }

    public static bool CanCharmAny(Player player, CharmTier tier, out ConvertFailure failure)
    {
        TargetChoice choice = FindCharmTarget(player, tier);
        failure = choice.Failure;
        return choice.Failure == ConvertFailure.None && choice.Index >= 0;
    }

    public static int ConvertWithCharm(Player player, CharmTier tier, out ConvertFailure failure)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float range = ConversionRules.EffectiveRangePixels(config.ConversionRangeTiles, tier);
        int maxMinions = ConversionRules.EffectiveMaxMinions(config.MaxMinions, tier);
        int damagePercent = ConversionRules.EffectiveDamagePercent(config.MinionDamagePercent, tier);
        int healthPercent = ConversionRules.EffectiveHealthPercent(config.MinionHealthPercent, tier);
        int attempts = ConversionRules.CharmCount(tier);
        int converted = 0;
        failure = ConvertFailure.None;

        for (int i = 0; i < attempts; i++)
        {
            TargetChoice choice = FindCharmTarget(player, range, maxMinions);
            if (choice.Failure != ConvertFailure.None || choice.Index < 0 || choice.Index >= Main.maxNPCs)
            {
                if (converted == 0)
                    failure = choice.Failure;
                break;
            }

            NPC target = Main.npc[choice.Index];
            if (!target.active || target.life <= 0)
            {
                if (converted == 0)
                    failure = ConvertFailure.NoTarget;
                break;
            }
            if (!ConvertTarget(player, target, damagePercent, healthPercent))
            {
                if (converted == 0)
                    failure = ConvertFailure.NoTarget;
                break;
            }
            converted++;
        }
        return converted;
    }

    public static bool TryConvertNearest(Player player, CharmTier tier, out ConvertFailure failure)
    {
        return ConvertWithCharm(player, tier, out failure) > 0;
    }

    static bool ConvertTarget(Player player, NPC target, int damagePercent, int healthPercent)
    {
        bool flying = IsFlyingEnemy(target);
        RangedStyle ranged = RangedStyleFor(target.type);
        var source = new EnemySnapshot(
            target.lifeMax,
            target.damage,
            target.defense,
            target.knockBackResist,
            target.width,
            target.height,
            flying,
            ranged);
        MinionStats stats = ConversionRules.ComputeStats(source, damagePercent, healthPercent);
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

        minion.Setup(player.whoAmI, player.name, sourceType, stats);
        minionNpc.netUpdate = true;
        BroadcastEffect(PacketType.CharmEffect, center);
        return true;
    }

    public static int DismissAll(Player player)
    {
        if (Main.npc == null)
            return 0;
        ModContent.GetInstance<MinionSaveSystem>().ClearPending(player.name);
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
            BroadcastEffect(PacketType.DismissEffect, center);
            dismissed++;
        }
        return dismissed;
    }

    public static bool IsFlyingEnemy(NPC target)
    {
        if (target.noGravity)
            return true;
        int ai = target.aiStyle;
        return ai == NPCAIStyleID.Flying
            || ai == NPCAIStyleID.FlyingFish
            || ai == NPCAIStyleID.Bat
            || ai == NPCAIStyleID.DemonEye
            || ai == NPCAIStyleID.CursedSkull
            || ai == NPCAIStyleID.HoveringFighter
            || ai == NPCAIStyleID.FlyingDutchman
            || ai == NPCAIStyleID.ElfCopter
            || ai == NPCAIStyleID.DD2Flying;
    }

    public static RangedStyle RangedStyleFor(int sourceType) => sourceType switch
    {
        NPCID.SkeletonArcher
            or NPCID.GoblinArcher
            or NPCID.ElfArcher
            or NPCID.CultistArcherBlue
            or NPCID.CultistArcherWhite
            or NPCID.Harpy => RangedStyle.Arrow,
        NPCID.SkeletonSniper
            or NPCID.TacticalSkeleton
            or NPCID.SkeletonCommando
            or NPCID.PirateDeadeye
            or NPCID.RayGunner
            or NPCID.GigaZapper
            or NPCID.VortexRifleman
            or NPCID.VortexSoldier
            or NPCID.GrayGrunt
            or NPCID.MartianOfficer
            or NPCID.BrainScrambler => RangedStyle.Gun,
        NPCID.FireImp => RangedStyle.Fire,
        NPCID.GoblinSorcerer
            or NPCID.DarkCaster
            or NPCID.Tim
            or NPCID.RuneWizard
            or NPCID.RaggedCaster
            or NPCID.RaggedCasterOpenCoat
            or NPCID.Necromancer
            or NPCID.NecromancerArmored
            or NPCID.DiabolistRed
            or NPCID.DiabolistWhite
            or NPCID.DesertDjinn => RangedStyle.Magic,
        NPCID.Hornet
            or NPCID.MossHornet
            or NPCID.HornetFatty
            or NPCID.HornetHoney
            or NPCID.HornetLeafy
            or NPCID.HornetSpikey
            or NPCID.HornetStingy
            or NPCID.BigHornetFatty
            or NPCID.BigHornetHoney
            or NPCID.BigHornetLeafy
            or NPCID.BigHornetSpikey
            or NPCID.BigHornetStingy
            or NPCID.LittleHornetFatty
            or NPCID.LittleHornetHoney
            or NPCID.LittleHornetLeafy
            or NPCID.LittleHornetSpikey
            or NPCID.LittleHornetStingy
            or NPCID.BigMossHornet
            or NPCID.LittleMossHornet
            or NPCID.TinyMossHornet
            or NPCID.GiantMossHornet => RangedStyle.Sting,
        NPCID.BoneThrowingSkeleton
            or NPCID.BoneThrowingSkeleton2
            or NPCID.BoneThrowingSkeleton3
            or NPCID.BoneThrowingSkeleton4 => RangedStyle.Bone,
        _ => RangedStyle.None,
    };

    /// <summary>
    /// Plays an effect locally in single player and sends it to every client on a server.
    /// </summary>
    static void BroadcastEffect(PacketType type, Vector2 center)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            ModPacket packet = ModContent.GetInstance<global::EnemyMinions.EnemyMinions>().GetPacket();
            packet.Write((byte)type);
            packet.Write(center.X);
            packet.Write(center.Y);
            packet.Send();
            return;
        }
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;
        if (type == PacketType.CharmEffect)
            PlayCharmEffect(center);
        else if (type == PacketType.DismissEffect)
            PlayDismissEffect(center);
    }

    public static void SendFailure(int playerIndex, ConvertFailure failure)
    {
        ModPacket packet = ModContent.GetInstance<global::EnemyMinions.EnemyMinions>().GetPacket();
        packet.Write((byte)PacketType.CharmFailed);
        packet.Write((byte)failure);
        packet.Send(toClient: playerIndex);
    }

    public static void ShowFailure(ConvertFailure failure)
    {
        string key = ConversionRules.FailureMessageKey(failure);
        Main.NewText(Language.GetTextValue(key), 255, 220, 120);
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
