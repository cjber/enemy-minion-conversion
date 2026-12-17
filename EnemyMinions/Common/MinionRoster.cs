using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace EnemyMinions.Common;

/// <summary>
/// The vanilla enemies a charm can turn into minions, grouped by when a player meets them.
/// Each entry sets the enemy's rank (which charm tier it needs), its minion role, its shot
/// style when it shoots, whether it flies and how many minion slots it takes. Bosses, worms
/// and other multi-part enemies, event mini-bosses and statue-only enemies are left out on purpose.
/// </summary>
public static class MinionRoster
{
    static readonly Dictionary<int, RosterEntry> entries = Build();

    public static IReadOnlyDictionary<int, RosterEntry> Entries => entries;

    public static bool TryGet(int type, out RosterEntry entry) => entries.TryGetValue(type, out entry);

    /// <summary>
    /// The roster entry for a live enemy, or false when it can never be charmed. Vanilla enemies
    /// must be on the roster. Modded enemies use the configured charm tier, with a role from their movement.
    /// </summary>
    public static bool TryGetEntry(NPC npc, MinionConfig config, out RosterEntry entry)
    {
        entry = default;
        if (IsMultiPart(npc))
            return false;
        if (npc.type < NPCID.Count)
            return entries.TryGetValue(npc.type, out entry);
        if (config.ModdedEnemies == ModdedEnemyCharm.Never)
            return false;
        entry = ConversionRules.UnlistedEntry((EnemyRank)(int)config.ModdedEnemies - 1, ConversionSystem.IsFlyingEnemy(npc));
        return true;
    }

    /// <summary>
    /// Worm bodies and other segmented enemies share one life pool through realLife; charming one
    /// piece would leave the rest of the body behind, so they are never charmable.
    /// </summary>
    public static bool IsMultiPart(NPC npc) => npc.realLife >= 0 || npc.aiStyle == NPCAIStyleID.Worm;

    static Dictionary<int, RosterEntry> Build()
    {
        var map = new Dictionary<int, RosterEntry>();

        void Add(EnemyRank rank, MinionRole role, RangedStyle ranged, bool flying, int cost, params int[] types)
        {
            foreach (int type in types)
                map[type] = new RosterEntry(rank, role, ranged, flying, cost);
        }

        void Brawlers(EnemyRank rank, params int[] types) => Add(rank, MinionRole.Brawler, RangedStyle.None, false, 1, types);
        void Hoppers(EnemyRank rank, params int[] types) => Add(rank, MinionRole.Hopper, RangedStyle.None, false, 1, types);
        void Flyers(EnemyRank rank, params int[] types) => Add(rank, MinionRole.Flyer, RangedStyle.None, true, 1, types);
        void Guards(EnemyRank rank, params int[] types) => Add(rank, MinionRole.Guard, RangedStyle.None, false, 1, types);
        void Shooters(EnemyRank rank, RangedStyle style, params int[] types) => Add(rank, MinionRole.Shooter, style, false, 1, types);
        void FlyingShooters(EnemyRank rank, RangedStyle style, params int[] types) => Add(rank, MinionRole.Shooter, style, true, 1, types);

        // Pre-Hardmode: the basic Obedience Charm.
        EnemyRank early = EnemyRank.PreHardmode;
        Brawlers(early,
            NPCID.Zombie, NPCID.BaldZombie, NPCID.PincushionZombie, NPCID.SlimedZombie, NPCID.SwampZombie,
            NPCID.TwiggyZombie, NPCID.FemaleZombie, NPCID.ZombieRaincoat, NPCID.ZombieEskimo, NPCID.TorchZombie,
            NPCID.ZombieMushroom, NPCID.ZombieMushroomHat, NPCID.BloodZombie, NPCID.Skeleton, NPCID.HeadacheSkeleton,
            NPCID.MisassembledSkeleton, NPCID.PantlessSkeleton, NPCID.SkeletonAlien, NPCID.SkeletonAstonaut,
            NPCID.SkeletonTopHat, NPCID.UndeadMiner, NPCID.UndeadViking, NPCID.GoblinPeon, NPCID.GoblinThief,
            NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.AngryBonesBigMuscle, NPCID.AngryBonesBigHelmet,
            NPCID.Crab, NPCID.WalkingAntlion, NPCID.SnowFlinx, NPCID.CochinealBeetle, NPCID.CyanBeetle,
            NPCID.LacBeetle, NPCID.FaceMonster, NPCID.SporeSkeleton, NPCID.Crawdad);
        Guards(early, NPCID.GoblinWarrior, NPCID.GraniteGolem);
        Hoppers(early,
            NPCID.BlueSlime, NPCID.IceSlime, NPCID.SandSlime, NPCID.JungleSlime, NPCID.SpikedJungleSlime,
            NPCID.SpikedIceSlime, NPCID.LavaSlime, NPCID.MotherSlime, NPCID.DungeonSlime, NPCID.UmbrellaSlime);
        Flyers(early,
            NPCID.DemonEye, NPCID.CataractEye, NPCID.SleepyEye, NPCID.DialatedEye, NPCID.GreenEye, NPCID.PurpleEye,
            NPCID.DemonEyeOwl, NPCID.DemonEyeSpaceship, NPCID.CaveBat, NPCID.JungleBat, NPCID.Hellbat, NPCID.IceBat,
            NPCID.SporeBat, NPCID.Vulture, NPCID.Raven, NPCID.Crimera, NPCID.EaterofSouls, NPCID.MeteorHead,
            NPCID.FlyingFish, NPCID.FlyingAntlion, NPCID.GraniteFlyer, NPCID.Ghost);
        Shooters(early, RangedStyle.Arrow, NPCID.GoblinArcher);
        Shooters(early, RangedStyle.Magic, NPCID.GoblinSorcerer, NPCID.DarkCaster, NPCID.Tim);
        Shooters(early, RangedStyle.Fire, NPCID.FireImp);
        Shooters(early, RangedStyle.Bone,
            NPCID.BoneThrowingSkeleton, NPCID.BoneThrowingSkeleton2, NPCID.BoneThrowingSkeleton3, NPCID.BoneThrowingSkeleton4);
        FlyingShooters(early, RangedStyle.Arrow, NPCID.Harpy);
        FlyingShooters(early, RangedStyle.Magic, NPCID.Demon, NPCID.VoodooDemon);
        FlyingShooters(early, RangedStyle.Sting,
            NPCID.Hornet, NPCID.HornetFatty, NPCID.HornetHoney, NPCID.HornetLeafy, NPCID.HornetSpikey, NPCID.HornetStingy);

        // Hardmode: the Greater Obedience Charm.
        EnemyRank hard = EnemyRank.Hardmode;
        Brawlers(hard,
            NPCID.Werewolf, NPCID.Mummy, NPCID.DarkMummy, NPCID.LightMummy, NPCID.BloodMummy, NPCID.Wolf,
            NPCID.Unicorn, NPCID.ChaosElemental, NPCID.DesertGhoul, NPCID.DesertGhoulCorruption,
            NPCID.DesertGhoulCrimson, NPCID.DesertGhoulHallow, NPCID.DesertLamiaLight, NPCID.DesertLamiaDark,
            NPCID.DesertBeast, NPCID.PirateDeckhand, NPCID.PirateCorsair, NPCID.MisterStabby, NPCID.Frankenstein,
            NPCID.SwampThing, NPCID.CreatureFromTheDeep, NPCID.Fritz, NPCID.ThePossessed, NPCID.Vampire,
            NPCID.BlackRecluse, NPCID.GiantWalkingAntlion, NPCID.RockGolem, NPCID.AnomuraFungus);
        Guards(hard, NPCID.ArmoredSkeleton, NPCID.PossessedArmor, NPCID.ArmoredViking);
        Add(hard, MinionRole.Guard, RangedStyle.None, false, 2, NPCID.GiantTortoise, NPCID.IceTortoise);
        Hoppers(hard,
            NPCID.ToxicSludge, NPCID.CorruptSlime, NPCID.Crimslime, NPCID.IlluminantSlime, NPCID.Herpling, NPCID.Derpling);
        Add(hard, MinionRole.Hopper, RangedStyle.None, false, 2,
            NPCID.RainbowSlime, NPCID.Mimic, NPCID.IceMimic, NPCID.BigMimicCorruption, NPCID.BigMimicCrimson,
            NPCID.BigMimicHallow, NPCID.BigMimicJungle);
        Flyers(hard,
            NPCID.Wraith, NPCID.Pixie, NPCID.IlluminantBat, NPCID.GiantBat, NPCID.GiantFlyingFox, NPCID.Slimer,
            NPCID.FloatyGross, NPCID.WanderingEye, NPCID.CursedHammer, NPCID.CrimsonAxe, NPCID.EnchantedSword,
            NPCID.Reaper, NPCID.GiantFlyingAntlion, NPCID.Parrot);
        Shooters(hard, RangedStyle.Arrow, NPCID.SkeletonArcher, NPCID.PirateCrossbower);
        Shooters(hard, RangedStyle.Gun, NPCID.PirateDeadeye, NPCID.SnowmanGangsta);
        Shooters(hard, RangedStyle.Magic, NPCID.RuneWizard, NPCID.Eyezor);
        Shooters(hard, RangedStyle.Frost, NPCID.SnowBalla, NPCID.IcyMerman);
        Add(hard, MinionRole.Shooter, RangedStyle.Gun, false, 2, NPCID.PirateCaptain);
        Add(hard, MinionRole.Shooter, RangedStyle.Magic, false, 2, NPCID.GoblinSummoner);
        Add(hard, MinionRole.Shooter, RangedStyle.Frost, false, 2, NPCID.IceGolem);
        FlyingShooters(hard, RangedStyle.Magic, NPCID.Gastropod, NPCID.DesertDjinn);
        FlyingShooters(hard, RangedStyle.Frost, NPCID.IceElemental, NPCID.AngryNimbus);
        FlyingShooters(hard, RangedStyle.Cursed, NPCID.Corruptor);
        FlyingShooters(hard, RangedStyle.Ichor, NPCID.IchorSticker);
        FlyingShooters(hard, RangedStyle.Sting, NPCID.MossHornet);

        // Post-Plantera: the Master Obedience Charm.
        EnemyRank late = EnemyRank.PostPlantera;
        Brawlers(late,
            NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword,
            NPCID.RustyArmoredBonesSwordNoArmor, NPCID.BlueArmoredBones, NPCID.BlueArmoredBonesMace,
            NPCID.BlueArmoredBonesNoPants, NPCID.BlueArmoredBonesSword, NPCID.HellArmoredBones,
            NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSword, NPCID.BoneLee, NPCID.Lihzahrd,
            NPCID.LihzahrdCrawler, NPCID.Butcher, NPCID.Psycho, NPCID.Splinterling, NPCID.Hellhound,
            NPCID.ZombieElf, NPCID.ZombieElfBeard, NPCID.ZombieElfGirl, NPCID.GingerbreadMan, NPCID.Nutcracker,
            NPCID.NutcrackerSpinning, NPCID.GrayGrunt, NPCID.GigaZapper, NPCID.BrainScrambler);
        Guards(late, NPCID.HellArmoredBonesSpikeShield);
        Add(late, MinionRole.Guard, RangedStyle.None, false, 2, NPCID.Paladin);
        Add(late, MinionRole.Brawler, RangedStyle.None, false, 2, NPCID.HeadlessHorseman, NPCID.Krampus);
        Hoppers(late, NPCID.HoppinJack);
        Flyers(late, NPCID.DungeonSpirit, NPCID.FlyingSnake, NPCID.Poltergeist, NPCID.DeadlySphere, NPCID.MartianDrone);
        Shooters(late, RangedStyle.Magic,
            NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat);
        Shooters(late, RangedStyle.Fire, NPCID.DiabolistRed, NPCID.DiabolistWhite, NPCID.SkeletonCommando);
        Shooters(late, RangedStyle.Gun,
            NPCID.SkeletonSniper, NPCID.TacticalSkeleton, NPCID.RayGunner, NPCID.MartianOfficer, NPCID.Nailhead);
        Shooters(late, RangedStyle.Arrow, NPCID.ElfArcher);
        Shooters(late, RangedStyle.Bone, NPCID.DrManFly);
        Add(late, MinionRole.Shooter, RangedStyle.Frost, false, 2, NPCID.Yeti);
        FlyingShooters(late, RangedStyle.Magic, NPCID.GiantCursedSkull);
        FlyingShooters(late, RangedStyle.Gun, NPCID.ElfCopter);
        FlyingShooters(late, RangedStyle.Frost, NPCID.Flocko);

        // Lunar Events: the Celestial Obedience Charm, crafted from pillar fragments.
        EnemyRank lunar = EnemyRank.Lunar;
        Brawlers(lunar, NPCID.SolarSpearman, NPCID.SolarSroller, NPCID.NebulaBeast, NPCID.StardustSpiderBig, NPCID.StardustSoldier);
        Guards(lunar, NPCID.SolarSolenian);
        Add(lunar, MinionRole.Brawler, RangedStyle.None, false, 2, NPCID.SolarDrakomire);
        Flyers(lunar, NPCID.SolarCorite, NPCID.NebulaHeadcrab, NPCID.StardustCellBig);
        Shooters(lunar, RangedStyle.Gun, NPCID.VortexRifleman, NPCID.VortexSoldier);
        Shooters(lunar, RangedStyle.Magic, NPCID.NebulaSoldier);
        FlyingShooters(lunar, RangedStyle.Sting, NPCID.VortexHornet);
        FlyingShooters(lunar, RangedStyle.Magic, NPCID.StardustJellyfishBig);
        Add(lunar, MinionRole.Shooter, RangedStyle.Sting, true, 2, NPCID.VortexHornetQueen);
        Add(lunar, MinionRole.Shooter, RangedStyle.Magic, true, 2, NPCID.NebulaBrain);

        return map;
    }
}
