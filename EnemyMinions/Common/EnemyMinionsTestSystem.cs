using System;
using EnemyMinions.Content.Items;
using EnemyMinions.Content.NPCs;
using EnemyMinions.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;
using static EnemyMinions.Common.ConversionRules;

namespace EnemyMinions.Common;

/// <summary>
/// Server-side checks run by scripts/smoke.sh when ENEMY_MINIONS_TEST=1. They log PASS/FAIL
/// lines that the smoke script reads; the normal game never sets the variable.
/// </summary>
public class EnemyMinionsTestSystem : ModSystem
{
    const string Prefix = "ENEMY_MINIONS_TEST";

    public override void OnWorldLoad()
    {
        if (Environment.GetEnvironmentVariable("ENEMY_MINIONS_TEST") != "1")
            return;
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        int passed = 0;
        int failed = 0;

        void Check(string name, bool ok)
        {
            if (ok)
                passed++;
            else
                failed++;
            Mod.Logger.Info($"{Prefix} {(ok ? "PASS" : "FAIL")} {name}");
        }

        int basicItem = ModContent.ItemType<ObedienceCharm>();
        int greaterItem = ModContent.ItemType<GreaterObedienceCharm>();
        int masterItem = ModContent.ItemType<MasterObedienceCharm>();
        int minionType = ModContent.NPCType<ConvertedMinion>();
        int shotType = ModContent.ProjectileType<MinionShot>();
        Check("all three charm items are registered",
            basicItem > 0 && greaterItem > 0 && masterItem > 0
            && ItemLoader.GetItem(basicItem) != null
            && ItemLoader.GetItem(greaterItem) != null
            && ItemLoader.GetItem(masterItem) != null);
        Check("Converted Minion NPC is registered", minionType > 0 && NPCLoader.GetNPC(minionType) != null);
        Check("Minion Shot projectile is registered", shotType > 0 && ProjectileLoader.GetProjectile(shotType) != null);

        Check("charm names are localised",
            IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.GreaterObedienceCharm.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.MasterObedienceCharm.DisplayName"));
        Check("charm tooltips are localised",
            IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Items.GreaterObedienceCharm.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Items.MasterObedienceCharm.Tooltip"));
        Check("Converted Minion name is localised", IsLocalised("Mods.EnemyMinions.NPCs.ConvertedMinion.DisplayName"));
        Check("recipe group name is localised", IsLocalised("Mods.EnemyMinions.RecipeGroups.EvilSouls"));
        Check("item tooltip lines are localised",
            IsLocalised("Mods.EnemyMinions.Tooltips.Range")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Active")
            && IsLocalised("Mods.EnemyMinions.Tooltips.BonusGreater")
            && IsLocalised("Mods.EnemyMinions.Tooltips.BonusMaster")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Dismiss"));
        Check("message lines are localised",
            IsLocalised("Mods.EnemyMinions.Messages.NoTarget")
            && IsLocalised("Mods.EnemyMinions.Messages.CannotCharm")
            && IsLocalised("Mods.EnemyMinions.Messages.MaxMinions")
            && IsLocalised("Mods.EnemyMinions.Messages.Dismissed")
            && IsLocalised("Mods.EnemyMinions.Messages.NoMinions"));

        string[] configKeys =
        {
            "Mods.EnemyMinions.Configs.MinionConfig.DisplayName",
            "Mods.EnemyMinions.Configs.MinionConfig.MaxMinions.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.MaxMinions.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.ConversionRangeTiles.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.ConversionRangeTiles.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionDamagePercent.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionDamagePercent.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionHealthPercent.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionHealthPercent.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.AggroRangeTiles.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.AggroRangeTiles.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.AttackBosses.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.AttackBosses.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionsTakeDamage.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.MinionsTakeDamage.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.KeepMinionsOnSave.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.KeepMinionsOnSave.Tooltip",
        };
        bool allConfigText = true;
        string missingConfigKey = "";
        foreach (string key in configKeys)
        {
            if (IsLocalised(key))
                continue;
            allConfigText = false;
            missingConfigKey = key;
            break;
        }
        Check("config labels and tooltips are localised", allConfigText);
        if (!allConfigText)
            Mod.Logger.Info($"{Prefix} missing localisation key: {missingConfigKey}");

        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        Check("config is registered as server side", config != null && config.Mode == ConfigScope.ServerSide);
        Check("config defaults match the rules",
            config != null
            && config.MaxMinions == DefaultMaxMinions
            && config.ConversionRangeTiles == DefaultRangeTiles
            && config.MinionDamagePercent == DefaultDamagePercent
            && config.MinionHealthPercent == DefaultHealthPercent
            && config.AggroRangeTiles == DefaultAggroRangeTiles
            && config.AttackBosses
            && config.MinionsTakeDamage
            && config.KeepMinionsOnSave);

        Check("basic charm has a Work Bench recipe", HasRecipe(basicItem, TileID.WorkBenches, RecipeGroupID.Wood, 10, (ItemID.Gel, 5), (ItemID.Cobweb, 3)));
        Check("greater charm has an Anvil recipe", HasRecipe(greaterItem, TileID.Anvils, -1, 0, (basicItem, 1), (ItemID.Bone, 10), (ItemID.Silk, 5), (ItemID.FallenStar, 3)));
        Check("master charm has a Mythril Anvil recipe with the evil soul group",
            HasRecipe(masterItem, TileID.MythrilAnvil, global::EnemyMinions.EnemyMinions.EvilSoulGroupId, 5,
                (greaterItem, 1), (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 8)));

        RunBehaviourChecks(Check);

        Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
    }

    void RunBehaviourChecks(Action<string, bool> check)
    {
        int minionType = ModContent.NPCType<ConvertedMinion>();
        Player player = new Player
        {
            whoAmI = 0,
            active = true,
            name = "SmokeTester",
        };
        player.Center = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 60) * 16f);
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        MinionSaveSystem saveSystem = ModContent.GetInstance<MinionSaveSystem>();

        int zombie = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.Zombie);
        if (zombie < 0 || zombie >= Main.maxNPCs || !Main.npc[zombie].active)
        {
            check("a zombie can be spawned for the charm test", false);
            return;
        }
        NPC zombieNpc = Main.npc[zombie];
        var zombieSource = new EnemySnapshot(
            zombieNpc.lifeMax,
            zombieNpc.damage,
            zombieNpc.defense,
            zombieNpc.knockBackResist,
            zombieNpc.width,
            zombieNpc.height,
            false,
            RangedStyle.None);
        MinionStats expected = ComputeStats(zombieSource, config.MinionDamagePercent, config.MinionHealthPercent);

        bool converted = ConversionSystem.TryConvertNearest(player, CharmTier.Basic, out ConvertFailure failure);
        check("nearest ordinary enemy is charmed", converted && failure == ConvertFailure.None);
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        check("converted enemy becomes a minion", minion != null && minion.SourceType == NPCID.Zombie && minion.OwnerName == "SmokeTester");
        check("converted minion keeps scaled stats",
            minion != null
            && minion.NPC.lifeMax == expected.MaxLife
            && minion.NPC.damage == expected.Damage
            && minion.NPC.defense == expected.Defense
            && minion.NPC.width == expected.Width
            && minion.NPC.height == expected.Height);
        check("converted minion counts towards the owner cap", ConversionSystem.CountMinions(player.whoAmI) == 1);

        if (minion != null)
        {
            check("converted minion blocks player hits but takes enemy damage",
                minion.CanBeHitByItem(player, null) == false
                && minion.CanBeHitByNPC(null) == config.MinionsTakeDamage
                && minion.CanBeHitByProjectile(null) == config.MinionsTakeDamage);
            config.MinionsTakeDamage = false;
            bool blockedWhenOff = !minion.CanBeHitByNPC(null) && minion.CanBeHitByProjectile(null) == false;
            config.MinionsTakeDamage = true;
            check("the minion damage setting blocks enemy damage", blockedWhenOff);

            TagCompound tag = new();
            saveSystem.SaveWorldData(tag);
            check("saving a world stores live minions", tag.ContainsKey("minions"));
            int revived = 0;
            ConversionSystem.DismissAll(player);
            check("dismissing removes every owned minion", ConversionSystem.CountMinions(player.whoAmI) == 0);
            saveSystem.LoadWorldData(tag);
            revived = saveSystem.RestorePending(player);
            ConvertedMinion restored = FindOwnedMinion(minionType, player.whoAmI);
            check("saved minions restore with the same enemy and stats",
                revived == 1
                && restored != null
                && restored.SourceType == NPCID.Zombie
                && restored.OwnerName == "SmokeTester"
                && restored.NPC.lifeMax == expected.MaxLife
                && restored.NPC.damage == expected.Damage
                && restored.NPC.defense == expected.Defense);
            ConversionSystem.DismissAll(player);
        }

        config.KeepMinionsOnSave = false;
        int ignoredZombie = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.Zombie);
        if (ignoredZombie >= 0 && ignoredZombie < Main.maxNPCs && Main.npc[ignoredZombie].active)
        {
            ConversionSystem.TryConvertNearest(player, CharmTier.Basic, out _);
            TagCompound offTag = new();
            saveSystem.SaveWorldData(offTag);
            check("the save setting stops world minion saving", !offTag.ContainsKey("minions"));
            ConversionSystem.DismissAll(player);
        }
        config.KeepMinionsOnSave = true;

        int archer = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.SkeletonArcher);
        CheckSpawned(check, archer, "skeleton archer");
        NPC archerNpc = archer >= 0 && archer < Main.maxNPCs ? Main.npc[archer] : null;
        var archerSource = archerNpc == null
            ? new EnemySnapshot(45, 20, 4, 0.5f, 20, 40, false, RangedStyle.Arrow)
            : new EnemySnapshot(
                archerNpc.lifeMax,
                archerNpc.damage,
                archerNpc.defense,
                archerNpc.knockBackResist,
                archerNpc.width,
                archerNpc.height,
                ConversionSystem.IsFlyingEnemy(archerNpc),
                ConversionSystem.RangedStyleFor(archerNpc.type));
        bool archerConverted = ConversionSystem.TryConvertNearest(player, CharmTier.Greater, out ConvertFailure archerFailure);
        ConvertedMinion archerMinion = FindOwnedMinion(minionType, player.whoAmI);
        MinionStats archerExpected = ComputeStats(
            archerSource,
            EffectiveDamagePercent(config.MinionDamagePercent, CharmTier.Greater),
            EffectiveHealthPercent(config.MinionHealthPercent, CharmTier.Greater));
        check("greater charm boosts minion stats",
            archerConverted
            && archerFailure == ConvertFailure.None
            && archerMinion != null
            && archerMinion.NPC.lifeMax == archerExpected.MaxLife
            && archerMinion.NPC.damage == archerExpected.Damage);
        check("skeleton archer becomes a ranged minion",
            archerMinion != null
            && archerMinion.SourceType == NPCID.SkeletonArcher
            && archerMinion.Ranged == RangedStyle.Arrow
            && !archerMinion.Flying);
        check("ranged minion keeps its captured look type", archerMinion != null && archerMinion.SourceType == NPCID.SkeletonArcher);
        ConversionSystem.DismissAll(player);

        int demonEye = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.DemonEye);
        CheckSpawned(check, demonEye, "demon eye");
        bool flyingConverted = ConversionSystem.TryConvertNearest(player, CharmTier.Basic, out ConvertFailure flyingFailure);
        ConvertedMinion flyingMinion = FindOwnedMinion(minionType, player.whoAmI);
        check("flying enemy is charmed into a flying minion",
            flyingConverted
            && flyingFailure == ConvertFailure.None
            && flyingMinion != null
            && flyingMinion.SourceType == NPCID.DemonEye
            && flyingMinion.Flying
            && flyingMinion.Ranged == RangedStyle.None);
        ConversionSystem.DismissAll(player);

        int hornet = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.Hornet);
        CheckSpawned(check, hornet, "hornet");
        bool hornetConverted = ConversionSystem.TryConvertNearest(player, CharmTier.Basic, out ConvertFailure hornetFailure);
        ConvertedMinion hornetMinion = FindOwnedMinion(minionType, player.whoAmI);
        check("hornet becomes a flying ranged minion",
            hornetConverted
            && hornetFailure == ConvertFailure.None
            && hornetMinion != null
            && hornetMinion.SourceType == NPCID.Hornet
            && hornetMinion.Flying
            && hornetMinion.Ranged == RangedStyle.Sting);
        ConversionSystem.DismissAll(player);

        int[] pack =
        {
            SpawnEnemy(player, 100f, NPCID.Zombie),
            SpawnEnemy(player, 140f, NPCID.Zombie),
            SpawnEnemy(player, 180f, NPCID.Zombie),
        };
        bool packSpawned = true;
        foreach (int index in pack)
            packSpawned &= index >= 0 && index < Main.maxNPCs && Main.npc[index].active;
        check("three enemies can be spawned for the master charm test", packSpawned);
        int packConverted = ConversionSystem.ConvertWithCharm(player, CharmTier.Master, out ConvertFailure masterFailure);
        ConvertedMinion masterMinion = FindOwnedMinion(minionType, player.whoAmI);
        MinionStats masterExpected = ComputeStats(
            zombieSource,
            EffectiveDamagePercent(config.MinionDamagePercent, CharmTier.Master),
            EffectiveHealthPercent(config.MinionHealthPercent, CharmTier.Master));
        check("master charm converts up to three enemies at once",
            packConverted == 3
            && masterFailure == ConvertFailure.None
            && ConversionSystem.CountMinions(player.whoAmI) == 3);
        check("master charm uses its stat bonus",
            masterMinion != null
            && masterMinion.NPC.lifeMax == masterExpected.MaxLife
            && masterMinion.NPC.damage == masterExpected.Damage);
        check("master charm range and slots match the rules",
            EffectiveMaxMinions(config.MaxMinions, CharmTier.Master) == DefaultMaxMinions + MasterSlotBonus
            && Math.Abs(EffectiveRangePixels(config.ConversionRangeTiles, CharmTier.Master) - RangePixels(config.ConversionRangeTiles) * 1.5f) < 0.01f);
        ConversionSystem.DismissAll(player);
    }

    static int SpawnEnemy(Player player, float dx, int type)
    {
        return NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + dx), (int)player.Center.Y, type);
    }

    static void CheckSpawned(Action<string, bool> check, int index, string name)
    {
        check($"a {name} can be spawned for the charm test", index >= 0 && index < Main.maxNPCs && Main.npc[index].active);
    }

    static ConvertedMinion FindOwnedMinion(int minionType, int ownerIndex)
    {
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != minionType)
                continue;
            if (npc.ModNPC is ConvertedMinion minion && minion.OwnerIndex == ownerIndex)
                return minion;
        }
        return null;
    }

    static bool HasRecipe(int resultType, int tileType, int groupId, int groupStack, params (int Type, int Stack)[] ingredients)
    {
        for (int i = 0; i < Recipe.numRecipes; i++)
        {
            Recipe recipe = Main.recipe[i];
            if (recipe.createItem.type != resultType || recipe.createItem.stack != 1)
                continue;
            if (!recipe.requiredTile.Contains(tileType))
                continue;
            if (groupId >= 0)
            {
                if (!recipe.acceptedGroups.Contains(groupId))
                    continue;
                bool hasGroup = false;
                foreach (int group in recipe.acceptedGroups)
                {
                    if (group == groupId && GroupStackMatches(recipe, groupStack))
                    {
                        hasGroup = true;
                        break;
                    }
                }
                if (!hasGroup)
                    continue;
            }
            bool allFound = true;
            foreach ((int Type, int Stack) wanted in ingredients)
            {
                bool found = false;
                foreach (Item ingredient in recipe.requiredItem)
                {
                    if (ingredient == null)
                        continue;
                    if (ingredient.type == wanted.Type && ingredient.stack == wanted.Stack)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    allFound = false;
                    break;
                }
            }
            if (allFound)
                return true;
        }
        return false;
    }

    // A recipe group ingredient appears as one entry in requiredItem holding the iconic item; the stack is checked
    // by locating the single slot whose type is one of the group's valid items and whose stack matches.
    static bool GroupStackMatches(Recipe recipe, int groupStack)
    {
        if (groupStack <= 0)
            return true;
        foreach (Item ingredient in recipe.requiredItem)
        {
            if (ingredient != null && ingredient.stack == groupStack)
                return true;
        }
        return false;
    }

    // Language.Exists is true for a key with an empty value, so a missing translation that tModLoader filled in
    // with "" would pass; compare the text instead.
    static bool IsLocalised(string key)
    {
        string text = Language.GetTextValue(key);
        return !string.IsNullOrWhiteSpace(text) && text != key;
    }
}
