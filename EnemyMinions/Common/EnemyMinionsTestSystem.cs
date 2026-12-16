using System;
using EnemyMinions.Content.Items;
using EnemyMinions.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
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

        int itemType = ModContent.ItemType<ObedienceCharm>();
        int minionType = ModContent.NPCType<ConvertedMinion>();
        Check("Obedience Charm item is registered", itemType > 0 && ItemLoader.GetItem(itemType) != null);
        Check("Converted Minion NPC is registered", minionType > 0 && NPCLoader.GetNPC(minionType) != null);

        Check("Obedience Charm name is localised", IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.DisplayName"));
        Check("Obedience Charm tooltip is localised", IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.Tooltip"));
        Check("Converted Minion name is localised", IsLocalised("Mods.EnemyMinions.NPCs.ConvertedMinion.DisplayName"));
        Check("item tooltip lines are localised",
            IsLocalised("Mods.EnemyMinions.Tooltips.Range")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Active")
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
            && config.MinionsTakeDamage);

        Check("Obedience Charm has a Work Bench recipe", HasRecipe(itemType));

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
        };
        player.Center = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 60) * 16f);
        MinionConfig config = ModContent.GetInstance<MinionConfig>();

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
            false);
        MinionStats expected = ComputeStats(zombieSource, config.MinionDamagePercent, config.MinionHealthPercent);

        bool converted = ConversionSystem.TryConvertNearest(player, config.ConversionRangeTiles, config.MaxMinions, out ConvertFailure failure);
        check("nearest ordinary enemy is charmed", converted && failure == ConvertFailure.None);
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        check("converted enemy becomes a minion", minion != null && minion.SourceType == NPCID.Zombie);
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
        }

        int dismissed = ConversionSystem.DismissAll(player);
        check("dismissing removes every owned minion", dismissed == 1 && ConversionSystem.CountMinions(player.whoAmI) == 0);

        int demonEye = NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + 100f), (int)player.Center.Y, NPCID.DemonEye);
        if (demonEye < 0 || demonEye >= Main.maxNPCs || !Main.npc[demonEye].active)
        {
            check("a demon eye can be spawned for the charm test", false);
            return;
        }
        bool flyingConverted = ConversionSystem.TryConvertNearest(player, config.ConversionRangeTiles, config.MaxMinions, out ConvertFailure flyingFailure);
        ConvertedMinion flyingMinion = FindOwnedMinion(minionType, player.whoAmI);
        check("flying enemy is charmed into a flying minion",
            flyingConverted
            && flyingFailure == ConvertFailure.None
            && flyingMinion != null
            && flyingMinion.SourceType == NPCID.DemonEye
            && flyingMinion.Flying);
        ConversionSystem.DismissAll(player);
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

    static bool HasRecipe(int resultType)
    {
        for (int i = 0; i < Recipe.numRecipes; i++)
        {
            Recipe recipe = Main.recipe[i];
            if (recipe.createItem.type != resultType || recipe.createItem.stack != 1)
                continue;
            if (!recipe.requiredTile.Contains(TileID.WorkBenches) || !recipe.acceptedGroups.Contains(RecipeGroupID.Wood))
                continue;
            bool hasGel = false;
            bool hasWood = false;
            foreach (Item ingredient in recipe.requiredItem)
            {
                if (ingredient == null)
                    continue;
                if (ingredient.type == ItemID.Gel && ingredient.stack == 5)
                    hasGel = true;
                if (ingredient.stack == 10)
                    hasWood = true;
            }
            if (hasGel && hasWood)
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
