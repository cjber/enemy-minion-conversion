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
        int celestialItem = ModContent.ItemType<CelestialObedienceCharm>();
        int minionType = ModContent.NPCType<ConvertedMinion>();
        int shotType = ModContent.ProjectileType<MinionShot>();
        int rallyItem = ModContent.ItemType<RallyStandard>();
        int bannerType = ModContent.ProjectileType<RallyBanner>();
        Check("all four charm items are registered",
            basicItem > 0 && greaterItem > 0 && masterItem > 0 && celestialItem > 0
            && ItemLoader.GetItem(basicItem) != null
            && ItemLoader.GetItem(greaterItem) != null
            && ItemLoader.GetItem(masterItem) != null
            && ItemLoader.GetItem(celestialItem) != null);
        Check("each charm tier maps to its item",
            CharmItem.ItemTypeFor(CharmTier.Basic) == basicItem
            && CharmItem.ItemTypeFor(CharmTier.Greater) == greaterItem
            && CharmItem.ItemTypeFor(CharmTier.Master) == masterItem
            && CharmItem.ItemTypeFor(CharmTier.Celestial) == celestialItem);
        Check("Converted Minion NPC is registered", minionType > 0 && NPCLoader.GetNPC(minionType) != null);
        Check("Minion Shot projectile is registered", shotType > 0 && ProjectileLoader.GetProjectile(shotType) != null);

        Check("Rally Standard and Rally Banner are registered",
            rallyItem > 0 && ItemLoader.GetItem(rallyItem) != null && bannerType > 0 && ProjectileLoader.GetProjectile(bannerType) != null);
        Check("Rally Standard text is localised",
            IsLocalised("Mods.EnemyMinions.Items.RallyStandard.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.RallyStandard.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Projectiles.RallyBanner.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Rally")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Recall")
            && IsLocalised("Mods.EnemyMinions.Messages.Rallied")
            && IsLocalised("Mods.EnemyMinions.Messages.Recalled")
            && IsLocalised("Mods.EnemyMinions.Messages.NoBanner")
            && IsLocalised("Mods.EnemyMinions.Messages.RallyTooFar"));
        Check("rank titles are localised",
            IsLocalised("Mods.EnemyMinions.Ranks.Veteran")
            && IsLocalised("Mods.EnemyMinions.Ranks.Elite")
            && IsLocalised("Mods.EnemyMinions.Ranks.Champion"));
        Check("Rally Standard has a Work Bench recipe", HasRecipe(rallyItem, TileID.WorkBenches, RecipeGroupID.Wood, 8, (ItemID.Silk, 6)));
        Check("charm names are localised",
            IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.GreaterObedienceCharm.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.MasterObedienceCharm.DisplayName")
            && IsLocalised("Mods.EnemyMinions.Items.CelestialObedienceCharm.DisplayName"));
        Check("charm tooltips are localised",
            IsLocalised("Mods.EnemyMinions.Items.ObedienceCharm.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Items.GreaterObedienceCharm.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Items.MasterObedienceCharm.Tooltip")
            && IsLocalised("Mods.EnemyMinions.Items.CelestialObedienceCharm.Tooltip"));
        Check("Converted Minion name is localised", IsLocalised("Mods.EnemyMinions.NPCs.ConvertedMinion.DisplayName"));
        Check("recipe group name is localised", IsLocalised("Mods.EnemyMinions.RecipeGroups.EvilSouls"));
        Check("item tooltip lines are localised",
            IsLocalised("Mods.EnemyMinions.Tooltips.Range")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Active")
            && IsLocalised("Mods.EnemyMinions.Tooltips.BonusGreater")
            && IsLocalised("Mods.EnemyMinions.Tooltips.BonusMaster")
            && IsLocalised("Mods.EnemyMinions.Tooltips.BonusCelestial")
            && IsLocalised("Mods.EnemyMinions.Tooltips.ReachBasic")
            && IsLocalised("Mods.EnemyMinions.Tooltips.ReachGreater")
            && IsLocalised("Mods.EnemyMinions.Tooltips.ReachMaster")
            && IsLocalised("Mods.EnemyMinions.Tooltips.ReachCelestial")
            && IsLocalised("Mods.EnemyMinions.Tooltips.ReachAll")
            && IsLocalised("Mods.EnemyMinions.Tooltips.Dismiss"));
        Check("message lines are localised",
            IsLocalised("Mods.EnemyMinions.Messages.NoTarget")
            && IsLocalised("Mods.EnemyMinions.Messages.CannotCharm")
            && IsLocalised("Mods.EnemyMinions.Messages.TooStrong")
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
            "Mods.EnemyMinions.Configs.MinionConfig.RequireStrongerCharms.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.RequireStrongerCharms.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.LargeEnemiesTakeMoreSlots.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.LargeEnemiesTakeMoreSlots.Tooltip",
            "Mods.EnemyMinions.Configs.MinionConfig.ModdedEnemies.Label",
            "Mods.EnemyMinions.Configs.MinionConfig.ModdedEnemies.Tooltip",
            "Mods.EnemyMinions.Configs.ModdedEnemyCharm.Never.Label",
            "Mods.EnemyMinions.Configs.ModdedEnemyCharm.Basic.Label",
            "Mods.EnemyMinions.Configs.ModdedEnemyCharm.Greater.Label",
            "Mods.EnemyMinions.Configs.ModdedEnemyCharm.Master.Label",
            "Mods.EnemyMinions.Configs.ModdedEnemyCharm.Celestial.Label",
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
            && config.RequireStrongerCharms
            && config.LargeEnemiesTakeMoreSlots
            && config.ModdedEnemies == ModdedEnemyCharm.Greater
            && config.AttackBosses
            && config.MinionsTakeDamage
            && config.KeepMinionsOnSave);

        Check("basic charm has a Work Bench recipe", HasRecipe(basicItem, TileID.WorkBenches, RecipeGroupID.Wood, 10, (ItemID.Gel, 5), (ItemID.Cobweb, 3)));
        Check("greater charm has an Anvil recipe", HasRecipe(greaterItem, TileID.Anvils, -1, 0, (basicItem, 1), (ItemID.Bone, 10), (ItemID.Silk, 5), (ItemID.FallenStar, 3)));
        Check("master charm has a Mythril Anvil recipe with the evil soul group",
            HasRecipe(masterItem, TileID.MythrilAnvil, global::EnemyMinions.EnemyMinions.EvilSoulGroupId, 5,
                (greaterItem, 1), (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 8)));
        Check("celestial charm has an Ancient Manipulator recipe",
            HasRecipe(celestialItem, TileID.LunarCraftingStation, -1, 0,
                (masterItem, 1), (ItemID.FragmentSolar, 4), (ItemID.FragmentVortex, 4),
                (ItemID.FragmentNebula, 4), (ItemID.FragmentStardust, 4)));

        RunRosterChecks(Check);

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

        int zombie = SpawnEnemy(player, 100f, NPCID.Zombie);
        if (zombie < 0 || zombie >= Main.maxNPCs || !Main.npc[zombie].active)
        {
            check("a zombie can be spawned for the charm test", false);
            return;
        }
        EnemySnapshot zombieSource = SourceOf(Main.npc[zombie]);
        MinionStats expected = ComputeStats(zombieSource, config.MinionDamagePercent, config.MinionHealthPercent);

        int converted = ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out TargetChoice failure);
        check("nearest ordinary enemy is charmed", converted == 1 && failure.Failure == ConvertFailure.None);
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        check("converted enemy becomes a minion", minion != null && minion.SourceType == NPCID.Zombie && minion.OwnerName == "SmokeTester");
        check("zombie becomes a melee brawler", minion != null && minion.Role == MinionRole.Brawler && !minion.Flying);
        check("converted minion keeps scaled stats",
            minion != null
            && minion.NPC.lifeMax == expected.MaxLife
            && minion.NPC.damage == expected.Damage
            && minion.NPC.defense == expected.Defense
            && minion.NPC.width == expected.Width
            && minion.NPC.height == expected.Height);
        check("converted minion uses one slot", ConversionSystem.UsedSlots(player.whoAmI) == 1);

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
            ConversionSystem.DismissAll(player);
            check("dismissing removes every owned minion", ConversionSystem.UsedSlots(player.whoAmI) == 0);
            saveSystem.LoadWorldData(tag);
            int revived = saveSystem.RestorePending(player);
            ConvertedMinion restored = FindOwnedMinion(minionType, player.whoAmI);
            check("saved minions restore with the same enemy, role and stats",
                revived == 1
                && restored != null
                && restored.SourceType == NPCID.Zombie
                && restored.OwnerName == "SmokeTester"
                && restored.Entry == minion.Entry
                && restored.NPC.lifeMax == expected.MaxLife
                && restored.NPC.damage == expected.Damage
                && restored.NPC.defense == expected.Defense);

            Player occupant = Main.player[player.whoAmI];
            Main.player[player.whoAmI] = player;
            try
            {
                // Someone else takes the owner's slot before the minion next updates.
                player.name = "Newcomer";
                restored?.AI();
                player.name = "SmokeTester";
                TagCompound awayTag = new();
                saveSystem.SaveWorldData(awayTag);
                saveSystem.LoadWorldData(awayTag);
                check("a minion whose owner left is saved and returns when they rejoin",
                    saveSystem.RestorePending(player) == 1 && FindOwnedMinion(minionType, player.whoAmI) != null);
            }
            finally
            {
                Main.player[player.whoAmI] = occupant;
            }
            ConversionSystem.DismissAll(player);
        }

        config.KeepMinionsOnSave = false;
        if (Spawned(SpawnEnemy(player, 100f, NPCID.Zombie)))
        {
            ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out _);
            TagCompound offTag = new();
            saveSystem.SaveWorldData(offTag);
            check("the save setting stops world minion saving", !offTag.ContainsKey("minions"));
        }
        config.KeepMinionsOnSave = true;
        Reset(player);

        int archer = SpawnEnemy(player, 100f, NPCID.SkeletonArcher);
        CheckSpawned(check, archer, "skeleton archer");
        int refused = ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out TargetChoice tooStrong);
        check("the basic charm refuses a Hardmode enemy and names the charm it needs",
            refused == 0 && tooStrong.Failure == ConvertFailure.TooStrong && tooStrong.RequiredTier == (int)CharmTier.Greater);
        EnemySnapshot archerSource = Spawned(archer) ? SourceOf(Main.npc[archer]) : default;
        int archerConverted = ConversionSystem.ConvertWithCharm(player, CharmTier.Greater, out TargetChoice archerFailure);
        ConvertedMinion archerMinion = FindOwnedMinion(minionType, player.whoAmI);
        MinionStats archerExpected = ComputeStats(
            archerSource,
            EffectiveDamagePercent(config.MinionDamagePercent, CharmTier.Greater),
            EffectiveHealthPercent(config.MinionHealthPercent, CharmTier.Greater));
        check("greater charm charms a Hardmode enemy with boosted stats",
            archerConverted == 1
            && archerFailure.Failure == ConvertFailure.None
            && archerMinion != null
            && archerMinion.NPC.lifeMax == archerExpected.MaxLife
            && archerMinion.NPC.damage == archerExpected.Damage);
        check("skeleton archer becomes an arrow shooter",
            archerMinion != null
            && archerMinion.SourceType == NPCID.SkeletonArcher
            && archerMinion.Role == MinionRole.Shooter
            && archerMinion.Ranged == RangedStyle.Arrow
            && !archerMinion.Flying);
        Reset(player);

        config.RequireStrongerCharms = false;
        SpawnEnemy(player, 100f, NPCID.SkeletonArcher);
        int ungated = ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out _);
        config.RequireStrongerCharms = true;
        check("turning off stronger charms lets the basic charm work on Hardmode enemies", ungated == 1);
        Reset(player);

        CheckRole(check, player, minionType, NPCID.GoblinArcher, CharmTier.Basic, "goblin archer becomes an arrow shooter",
            m => m.Role == MinionRole.Shooter && m.Ranged == RangedStyle.Arrow && !m.Flying);
        CheckRole(check, player, minionType, NPCID.DemonEye, CharmTier.Basic, "demon eye becomes a flyer",
            m => m.Role == MinionRole.Flyer && m.Flying && m.Ranged == RangedStyle.None);
        CheckRole(check, player, minionType, NPCID.Hornet, CharmTier.Basic, "hornet becomes a flying stinger shooter",
            m => m.Role == MinionRole.Shooter && m.Flying && m.Ranged == RangedStyle.Sting);
        CheckRole(check, player, minionType, NPCID.BlueSlime, CharmTier.Basic, "blue slime becomes a hopper",
            m => m.Role == MinionRole.Hopper && !m.Flying);
        CheckRole(check, player, minionType, NPCID.GoblinWarrior, CharmTier.Basic, "goblin warrior becomes a guard",
            m => m.Role == MinionRole.Guard && m.NPC.knockBackResist == 0f);

        SpawnEnemy(player, 100f, NPCID.Mimic);
        ConversionSystem.ConvertWithCharm(player, CharmTier.Greater, out _);
        check("a mimic takes two minion slots", ConversionSystem.UsedSlots(player.whoAmI) == 2);
        Reset(player);
        config.LargeEnemiesTakeMoreSlots = false;
        SpawnEnemy(player, 100f, NPCID.Mimic);
        ConversionSystem.ConvertWithCharm(player, CharmTier.Greater, out _);
        config.LargeEnemiesTakeMoreSlots = true;
        check("turning off large enemy slots makes a mimic take one slot", ConversionSystem.UsedSlots(player.whoAmI) == 1);
        Reset(player);

        int worm = SpawnEnemy(player, 100f, NPCID.GiantWormHead);
        if (Spawned(worm))
        {
            check("worm enemies are not on the roster", !MinionRoster.TryGetEntry(Main.npc[worm], config, out _));
            int wormConverted = ConversionSystem.ConvertWithCharm(player, CharmTier.Celestial, out TargetChoice wormFailure);
            check("charming a worm fails with cannot charm", wormConverted == 0 && wormFailure.Failure == ConvertFailure.NotOnRoster);
        }
        else
        {
            CheckSpawned(check, worm, "giant worm");
        }
        Reset(player);

        SpawnEnemy(player, 100f, NPCID.SolarSolenian);
        int lunarRefused = ConversionSystem.ConvertWithCharm(player, CharmTier.Master, out TargetChoice lunarFailure);
        check("the master charm refuses Lunar Event enemies",
            lunarRefused == 0 && lunarFailure.Failure == ConvertFailure.TooStrong && lunarFailure.RequiredTier == (int)CharmTier.Celestial);
        int lunarConverted = ConversionSystem.ConvertWithCharm(player, CharmTier.Celestial, out _);
        ConvertedMinion lunar = FindOwnedMinion(minionType, player.whoAmI);
        check("the celestial charm charms a selenian into a guard",
            lunarConverted == 1 && lunar != null && lunar.SourceType == NPCID.SolarSolenian && lunar.Role == MinionRole.Guard);
        Reset(player);

        int[] pack =
        {
            SpawnEnemy(player, 100f, NPCID.Zombie),
            SpawnEnemy(player, 140f, NPCID.Zombie),
            SpawnEnemy(player, 180f, NPCID.Zombie),
        };
        bool packSpawned = true;
        foreach (int index in pack)
            packSpawned &= Spawned(index);
        check("three enemies can be spawned for the master charm test", packSpawned);
        int packConverted = ConversionSystem.ConvertWithCharm(player, CharmTier.Master, out TargetChoice masterFailure);
        ConvertedMinion masterMinion = FindOwnedMinion(minionType, player.whoAmI);
        MinionStats masterExpected = ComputeStats(
            zombieSource,
            EffectiveDamagePercent(config.MinionDamagePercent, CharmTier.Master),
            EffectiveHealthPercent(config.MinionHealthPercent, CharmTier.Master));
        check("master charm converts up to three enemies at once",
            packConverted == 3
            && masterFailure.Failure == ConvertFailure.None
            && ConversionSystem.UsedSlots(player.whoAmI) == 3);
        check("master charm uses its stat bonus",
            masterMinion != null
            && masterMinion.NPC.lifeMax == masterExpected.MaxLife
            && masterMinion.NPC.damage == masterExpected.Damage);
        check("master charm range and slots match the rules",
            EffectiveMaxMinions(config.MaxMinions, CharmTier.Master) == DefaultMaxMinions + MasterSlotBonus
            && Math.Abs(EffectiveRangePixels(config.ConversionRangeTiles, CharmTier.Master) - RangePixels(config.ConversionRangeTiles) * 1.5f) < 0.01f);
        Reset(player);

        RunVeterancyChecks(check, player, minionType, saveSystem);
        RunRallyChecks(check, player, minionType);
    }

    void RunVeterancyChecks(Action<string, bool> check, Player player, int minionType, MinionSaveSystem saveSystem)
    {
        SpawnEnemy(player, 100f, NPCID.Zombie);
        ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out _);
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        if (minion == null)
        {
            check("a zombie can be charmed for the veterancy checks", false);
            return;
        }
        int baseDamage = minion.NPC.damage;
        int baseLife = minion.NPC.lifeMax;
        check("a new minion is a recruit with no experience", minion.Rank == Veterancy.Recruit && minion.Xp == 0);

        minion.AddXp(VeteranXp - 1);
        check("a minion short of the threshold stays a recruit", minion.Rank == Veterancy.Recruit && minion.NPC.damage == baseDamage);
        minion.AddXp(1);
        check("reaching the threshold promotes a minion to veteran with stronger stats",
            minion.Rank == Veterancy.Veteran
            && minion.NPC.damage == PromoteStat(baseDamage, Veterancy.Recruit, Veterancy.Veteran)
            && minion.NPC.lifeMax == PromoteStat(baseLife, Veterancy.Recruit, Veterancy.Veteran)
            && minion.NPC.life == minion.NPC.lifeMax);

        Rectangle hover = new Rectangle(0, 0, 16, 16);
        minion.ModifyHoverBoundingBox(ref hover);
        check("hovering anywhere on a minion's body finds it", hover == minion.NPC.Hitbox && hover.Height > 16);

        string title = "Zombie";
        minion.ModifyTypeName(ref title);
        check("a veteran's hover name carries its rank and enemy", title.Contains("Veteran") && title.Contains(Lang.GetNPCNameValue(NPCID.Zombie)));

        int xpBefore = minion.Xp;
        int sourceIndex = minion.NPC.whoAmI;
        int sourceId = minion.Identity;
        Projectile wrongSource = SpawnTestShot(sourceIndex, sourceId + 1, Main.myPlayer, true);
        int clientOwner = Main.myPlayer == 0 ? 1 : 0;
        Projectile clientShot = SpawnTestShot(sourceIndex, sourceId, clientOwner, true);
        Projectile clientNpcShot = SpawnTestShot(sourceIndex, sourceId, Main.myPlayer, false);
        check("a shot from a different minion identity earns no experience",
            wrongSource != null && !ConversionSystem.CreditShotHit(wrongSource, 40) && minion.Xp == xpBefore);
        check("a client supplied shot earns no experience",
            clientShot != null && clientNpcShot != null
            && !ConversionSystem.CreditShotHit(clientShot, 40)
            && !ConversionSystem.CreditShotHit(clientNpcShot, 40)
            && minion.Xp == xpBefore);
        NPC shotTarget = new() { Center = minion.NPC.Center + Vector2.UnitX * 80f };
        Projectile ownShot;
        Projectile oldShot;
        Player previous = Main.player[player.whoAmI];
        Main.player[player.whoAmI] = player;
        try
        {
            ownShot = minion.FireShot(shotTarget);
            oldShot = minion.FireShot(shotTarget);
            NPC.HitModifiers modifiers = default;
            ownShot?.ModProjectile.ModifyHitNPC(shotTarget, ref modifiers);
            check("the owner gets credit before a lethal strike", shotTarget.playerInteraction[player.whoAmI]);
            ownShot?.ModProjectile.OnHitNPC(shotTarget, default, 40);
            check("a hit by the server owned minion shot credits its source minion",
                ownShot != null && minion.Xp == xpBefore + 40);
        }
        finally
        {
            Main.player[player.whoAmI] = previous;
        }
        DeactivateShots(wrongSource, clientShot, clientNpcShot, ownShot);

        TagCompound tag = new();
        saveSystem.SaveWorldData(tag);
        ConversionSystem.DismissAll(player);
        saveSystem.LoadWorldData(tag);
        saveSystem.RestorePending(player);
        ConvertedMinion restored = FindOwnedMinion(minionType, player.whoAmI);
        check("rank, experience and stats survive a save and reload",
            restored != null
            && restored.Rank == Veterancy.Veteran
            && restored.Xp == xpBefore + 40
            && restored.NPC.damage == minion.NPC.damage
            && restored.NPC.lifeMax == minion.NPC.lifeMax);
        NPC lateTarget = new();
        NPC.HitModifiers lateModifiers = default;
        oldShot?.ModProjectile.ModifyHitNPC(lateTarget, ref lateModifiers);
        check("a different player in the same slot gets no credit", !lateTarget.playerInteraction[player.whoAmI]);
        Main.player[player.whoAmI] = player;
        try
        {
            oldShot?.ModProjectile.ModifyHitNPC(lateTarget, ref lateModifiers);
            check("an in-flight shot still credits its player after dismissal", lateTarget.playerInteraction[player.whoAmI]);
        }
        finally
        {
            Main.player[player.whoAmI] = previous;
        }
        int restoredXp = restored?.Xp ?? 0;
        check("a shot from before a reload earns no experience",
            oldShot != null
            && !ConversionSystem.CreditShotHit(oldShot, 40)
            && restored != null && restored.Identity != sourceId && restored.Xp == restoredXp);
        DeactivateShots(oldShot);

        if (restored != null)
        {
            int veteranDamage = restored.NPC.damage;
            restored.AddXp(ChampionXp);
            check("enough experience in one gain jumps straight to champion",
                restored.Rank == Veterancy.Champion
                && restored.NPC.damage == PromoteStat(veteranDamage, Veterancy.Veteran, Veterancy.Champion));
        }
        Reset(player);
    }

    void RunRallyChecks(Action<string, bool> check, Player player, int minionType)
    {
        int bannerType = ModContent.ProjectileType<RallyBanner>();
        SpawnEnemy(player, 100f, NPCID.Zombie);
        ConversionSystem.ConvertWithCharm(player, CharmTier.Basic, out _);
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        if (minion == null)
        {
            check("a zombie can be charmed for the rally checks", false);
            return;
        }

        Vector2 far = player.Center + new Vector2(RallyReachTiles * TilePixels + 200f, 0f);
        check("a banner cannot be planted out of reach", !ConversionSystem.PlantBanner(player, far) && ConversionSystem.RallyPoint(player.whoAmI) == null);

        Vector2 spot = player.Center + new Vector2(700f, 0f);
        check("a banner can be planted within reach", ConversionSystem.PlantBanner(player, spot));
        Vector2? first = ConversionSystem.RallyPoint(player.whoAmI);
        check("the banner stands where it was planted", first.HasValue && Math.Abs(first.Value.X - spot.X) <= 16f);
        ConversionSystem.PlantBanner(player, player.Center + new Vector2(500f, 0f));
        int banners = 0;
        foreach (Projectile projectile in Main.projectile)
        {
            if (projectile.active && projectile.type == bannerType && projectile.owner == player.whoAmI)
                banners++;
        }
        Vector2? second = ConversionSystem.RallyPoint(player.whoAmI);
        check("planting again moves the one banner", banners == 1 && second.HasValue && first.HasValue && second.Value.X < first.Value.X);

        Player previous = Main.player[player.whoAmI];
        Main.player[player.whoAmI] = player;
        player.active = true;
        player.dead = false;
        player.Center = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 60) * 16f);
        ConversionSystem.RecallBanner(player);
        minion.NPC.Center = player.Center + new Vector2(300f, 0f);
        minion.NPC.velocity = Vector2.Zero;
        minion.AI();
        bool followsOwner = minion.NPC.velocity.X < 0f;
        ConversionSystem.PlantBanner(player, player.Center + new Vector2(600f, 0f));
        minion.NPC.velocity = Vector2.Zero;
        minion.AI();
        bool holdsBanner = minion.NPC.velocity.X > 0f;
        check("a rallied minion walks to the banner instead of following its owner", followsOwner && holdsBanner);

        check("recalling removes the banner", ConversionSystem.RecallBanner(player) && ConversionSystem.RallyPoint(player.whoAmI) == null);
        check("recalling with no banner reports nothing to recall", !ConversionSystem.RecallBanner(player));
        Main.player[player.whoAmI] = previous;
        Reset(player);
    }

    /// <summary>
    /// Every roster key must be a real vanilla enemy that is not a boss or a worm segment, so a
    /// typo or a game update that renumbers an ID shows up here rather than in play.
    /// </summary>
    static void RunRosterChecks(Action<string, bool> check)
    {
        string bad = "";
        foreach (var (type, entry) in MinionRoster.Entries)
        {
            bool ok = type > 0
                && type < NPCID.Count
                && ContentSamples.NpcsByNetId.TryGetValue(type, out NPC sample)
                && !sample.boss
                && !sample.friendly
                && !sample.townNPC
                && sample.aiStyle != NPCAIStyleID.Worm
                && entry == SanitizeEntry(entry);
            if (!ok)
                bad += $" {type}";
        }
        check($"every roster enemy is a real non-boss, non-worm vanilla enemy{(bad.Length > 0 ? ":" + bad : "")}", bad.Length == 0);
        int[] ranks = new int[4];
        foreach (RosterEntry entry in MinionRoster.Entries.Values)
            ranks[(int)entry.Rank]++;
        check("the roster covers every stage of the game", ranks[0] > 0 && ranks[1] > 0 && ranks[2] > 0 && ranks[3] > 0);
    }

    static void CheckRole(Action<string, bool> check, Player player, int minionType, int type, CharmTier tier, string name, Func<ConvertedMinion, bool> expect)
    {
        int index = SpawnEnemy(player, 100f, type);
        int converted = Spawned(index) ? ConversionSystem.ConvertWithCharm(player, tier, out _) : 0;
        ConvertedMinion minion = FindOwnedMinion(minionType, player.whoAmI);
        check(name, converted == 1 && minion != null && minion.SourceType == type && expect(minion));
        Reset(player);
    }

    static EnemySnapshot SourceOf(NPC npc)
    {
        MinionRoster.TryGet(npc.type, out RosterEntry entry);
        return new EnemySnapshot(npc.lifeMax, npc.damage, npc.defense, npc.knockBackResist, npc.width, npc.height, entry);
    }

    static bool Spawned(int index) => index >= 0 && index < Main.maxNPCs && Main.npc[index].active;

    /// <summary>
    /// Dismisses the tester's minions and removes every leftover enemy so the next check picks
    /// only the enemy it spawns.
    /// </summary>
    static void Reset(Player player)
    {
        ConversionSystem.DismissAll(player);
        foreach (NPC npc in Main.npc)
            npc.active = false;
    }

    static int SpawnEnemy(Player player, float dx, int type)
    {
        return NPC.NewNPC(new EntitySource_Parent(player), (int)(player.Center.X + dx), (int)player.Center.Y, type);
    }

    static Projectile SpawnTestShot(int sourceIndex, int sourceId, int owner, bool npcProj)
    {
        if (sourceIndex < 0 || sourceIndex >= Main.npc.Length)
            return null;
        int index = Projectile.NewProjectile(
            new EntitySource_Parent(Main.npc[sourceIndex]),
            Main.npc[sourceIndex].Center,
            Vector2.Zero,
            ModContent.ProjectileType<MinionShot>(),
            0,
            0f,
            owner,
            (float)RangedStyle.None);
        if (index < 0 || index >= Main.maxProjectiles || index >= Main.projectile.Length || !Main.projectile[index].active)
            return null;
        Projectile shot = Main.projectile[index];
        shot.timeLeft = 600;
        shot.npcProj = npcProj;
        if (shot.ModProjectile is MinionShot minionShot)
            minionShot.SetSource(sourceIndex, sourceId, Main.player[0]);
        return shot;
    }

    static void DeactivateShots(params Projectile[] shots)
    {
        foreach (Projectile shot in shots)
        {
            if (shot != null)
                shot.active = false;
        }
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
