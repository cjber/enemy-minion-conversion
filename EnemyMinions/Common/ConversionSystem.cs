using System;
using EnemyMinions.Content.Items;
using EnemyMinions.Content.NPCs;
using EnemyMinions.Content.Projectiles;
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
    Rally = 6,
    Recall = 7,
    PromotionEffect = 9,
}

public static class ConversionSystem
{
    /// <summary>
    /// The minion slots a player's converted minions take up.
    /// </summary>
    public static int UsedSlots(int ownerIndex)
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
                count += minion.SlotCost;
        }
        return count;
    }

    public static TargetSnapshot Snapshot(NPC npc, Vector2 referenceCenter) => Snapshot(npc, referenceCenter, ConversionRules.NeverCharmable, 1);

    /// <summary>
    /// A snapshot for charming, carrying the charm tier the enemy needs and the slots it takes.
    /// </summary>
    public static TargetSnapshot CharmSnapshot(NPC npc, Vector2 referenceCenter, MinionConfig config)
    {
        if (!MinionRoster.TryGetEntry(npc, config, out RosterEntry entry))
            return Snapshot(npc, referenceCenter, ConversionRules.NeverCharmable, 1);
        return Snapshot(
            npc,
            referenceCenter,
            ConversionRules.RequiredTier(entry.Rank, config.RequireStrongerCharms),
            ConversionRules.SlotCost(entry, config.LargeEnemiesTakeMoreSlots));
    }

    static TargetSnapshot Snapshot(NPC npc, Vector2 referenceCenter, int requiredTier, int slotCost)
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
            Vector2.Distance(npc.Center, referenceCenter),
            requiredTier,
            slotCost);
    }

    public static TargetChoice FindCharmTarget(Player player, CharmTier tier)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float range = ConversionRules.EffectiveRangePixels(config.ConversionRangeTiles, tier);
        int maxMinions = ConversionRules.EffectiveMaxMinions(config.MaxMinions, tier);
        return FindCharmTarget(player, range, maxMinions, tier, config);
    }

    static TargetChoice FindCharmTarget(Player player, float rangePixels, int maxSlots, CharmTier tier, MinionConfig config)
    {
        int used = UsedSlots(player.whoAmI);
        int count = Math.Min(Main.maxNPCs, Main.npc.Length);
        TargetSnapshot[] snapshots = new TargetSnapshot[count];
        for (int i = 0; i < count; i++)
        {
            // Converted minions are never targets, so they stay out of the failure report too.
            NPC npc = Main.npc[i];
            snapshots[i] = npc.ModNPC is ConvertedMinion ? default : CharmSnapshot(npc, player.Center, config);
        }
        return ConversionRules.ChooseConvertTarget(snapshots, used, maxSlots, rangePixels, tier);
    }

    public static bool CanCharmAny(Player player, CharmTier tier, out TargetChoice choice)
    {
        choice = FindCharmTarget(player, tier);
        return choice.Failure == ConvertFailure.None && choice.Index >= 0;
    }

    /// <summary>
    /// Charms up to the tier's charm count of the nearest charmable enemies. Returns how many were
    /// converted; when none were, failure says why, with the charm tier the nearest enemy needed.
    /// </summary>
    public static int ConvertWithCharm(Player player, CharmTier tier, out TargetChoice failure)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float range = ConversionRules.EffectiveRangePixels(config.ConversionRangeTiles, tier);
        int maxMinions = ConversionRules.EffectiveMaxMinions(config.MaxMinions, tier);
        int damagePercent = ConversionRules.EffectiveDamagePercent(config.MinionDamagePercent, tier);
        int healthPercent = ConversionRules.EffectiveHealthPercent(config.MinionHealthPercent, tier);
        int attempts = ConversionRules.CharmCount(tier);
        int converted = 0;
        failure = new TargetChoice(-1, ConvertFailure.None);

        for (int i = 0; i < attempts; i++)
        {
            TargetChoice choice = FindCharmTarget(player, range, maxMinions, tier, config);
            if (choice.Failure != ConvertFailure.None || choice.Index < 0 || choice.Index >= Main.maxNPCs)
            {
                if (converted == 0)
                    failure = choice;
                break;
            }

            NPC target = Main.npc[choice.Index];
            if (!target.active || target.life <= 0 || !MinionRoster.TryGetEntry(target, config, out RosterEntry entry))
            {
                if (converted == 0)
                    failure = new TargetChoice(-1, ConvertFailure.NoTarget);
                break;
            }
            if (!ConvertTarget(player, target, entry, ConversionRules.SlotCost(entry, config.LargeEnemiesTakeMoreSlots), damagePercent, healthPercent))
            {
                if (converted == 0)
                    failure = new TargetChoice(-1, ConvertFailure.NoTarget);
                break;
            }
            converted++;
        }
        return converted;
    }

    static bool ConvertTarget(Player player, NPC target, RosterEntry entry, int slotCost, int damagePercent, int healthPercent)
    {
        var source = new EnemySnapshot(
            target.lifeMax,
            target.damage,
            target.defense,
            target.knockBackResist,
            target.width,
            target.height,
            entry with { SlotCost = slotCost });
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
        // NewNPC places the default 24 px body, so put the resized body back where the enemy stood.
        minionNpc.Center = center;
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

    /// <summary>
    /// Where this player's rally banner stands, or null when none is planted.
    /// </summary>
    public static Vector2? RallyPoint(int ownerIndex)
    {
        RallyBanner banner = FindBanner(ownerIndex);
        return banner?.Projectile.Bottom;
    }

    static RallyBanner FindBanner(int ownerIndex)
    {
        int type = ModContent.ProjectileType<RallyBanner>();
        foreach (Projectile projectile in Main.projectile)
        {
            if (projectile.active && projectile.type == type && projectile.owner == ownerIndex && projectile.ModProjectile is RallyBanner banner)
                return banner;
        }
        return null;
    }

    /// <summary>
    /// Plants the player's one rally banner on the ground below the point, replacing any earlier one.
    /// Returns false when the point is out of reach.
    /// </summary>
    public static bool PlantBanner(Player player, Vector2 point)
    {
        if (!ConversionRules.RallyPlantAllowed(Vector2.Distance(player.Center, point)))
            return false;
        RecallBanner(player);
        Point tile = point.ToTileCoordinates();
        if (!WorldGen.InWorld(tile.X, tile.Y, 2))
            return false;
        int limit = Math.Min(Main.maxTilesY - 2, tile.Y + 40);
        int y = tile.Y;
        while (y < limit && !WorldGen.SolidOrSlopedTile(tile.X, y))
            y++;
        Vector2 ground = new Vector2(tile.X * 16f + 8f, y * 16f);
        Projectile.NewProjectile(new EntitySource_Parent(player), ground - new Vector2(0f, RallyBanner.BannerHeight / 2f), Vector2.Zero, ModContent.ProjectileType<RallyBanner>(), 0, 0f, player.whoAmI);
        return true;
    }

    public static bool RecallBanner(Player player)
    {
        RallyBanner banner = FindBanner(player.whoAmI);
        if (banner == null)
            return false;
        banner.Projectile.Kill();
        return true;
    }

    // A server-owned shot can outlive its minion and even the reuse of its NPC slot.
    public static bool CreditShotHit(Projectile projectile, int damageDealt)
    {
        if (damageDealt <= 0 || Main.netMode == NetmodeID.MultiplayerClient || projectile == null || !projectile.active)
            return false;
        if (projectile.owner != Main.myPlayer || !projectile.npcProj)
            return false;
        if (projectile.ModProjectile is not MinionShot shot)
            return false;
        int minionIndex = shot.SourceMinionIndex;
        if (minionIndex < 0 || minionIndex >= Main.maxNPCs || Main.npc == null || minionIndex >= Main.npc.Length)
            return false;
        NPC npc = Main.npc[minionIndex];
        if (npc?.ModNPC is not ConvertedMinion minion || minion.OwnerIndex < 0 || minion.OwnerIndex >= Main.maxPlayers)
            return false;
        if (!ConversionRules.IsSameSourceMinion(
            shot.SourceMinionIndex,
            shot.SourceMinionId,
            npc.whoAmI,
            minion.Identity,
            npc.active && npc.life > 0,
            minion.Initialized))
            return false;
        minion.AddXp(damageDealt);
        return true;
    }

    public static void BroadcastPromotion(Vector2 center, Veterancy rank)
    {
        if (Main.netMode != NetmodeID.Server)
            return;
        ModPacket packet = ModContent.GetInstance<global::EnemyMinions.EnemyMinions>().GetPacket();
        packet.Write((byte)PacketType.PromotionEffect);
        packet.Write(center.X);
        packet.Write(center.Y);
        packet.Write((byte)rank);
        packet.Send();
    }

    public static void PlayPromotionEffect(Vector2 center, Veterancy rank)
    {
        if (Main.netMode == NetmodeID.Server)
            return;
        SoundEngine.PlaySound(SoundID.Item29, center);
        int dustType = rank switch
        {
            Veterancy.Champion => DustID.GoldCoin,
            Veterancy.Elite => DustID.SilverCoin,
            _ => DustID.CopperCoin,
        };
        for (int i = 0; i < 14; i++)
        {
            Vector2 velocity = new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(-3.2f, -1f));
            Dust dust = Dust.NewDustPerfect(center + new Vector2(Main.rand.NextFloat(-10f, 10f), -8f), dustType, velocity, 0, default, 1.1f);
            dust.noGravity = true;
        }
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

    public static void SendFailure(int playerIndex, TargetChoice failure)
    {
        ModPacket packet = ModContent.GetInstance<global::EnemyMinions.EnemyMinions>().GetPacket();
        packet.Write((byte)PacketType.CharmFailed);
        packet.Write((byte)failure.Failure);
        packet.Write((byte)Math.Max(0, failure.RequiredTier));
        packet.Write((byte)failure.SlotsNeeded);
        packet.Write((byte)failure.SlotsFree);
        packet.Send(toClient: playerIndex);
    }

    public static void ShowFailure(TargetChoice failure)
    {
        string key = ConversionRules.FailureMessageKey(failure.Failure, failure.SlotsFree);
        string message = failure.Failure == ConvertFailure.MinionCap
            ? Language.GetTextValue(key, failure.SlotsNeeded, failure.SlotsFree)
            : Language.GetTextValue(key, Lang.GetItemNameValue(CharmItem.ItemTypeFor(ConversionRules.NormalizeTier(failure.RequiredTier))));
        Main.NewText(message, 255, 220, 120);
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
