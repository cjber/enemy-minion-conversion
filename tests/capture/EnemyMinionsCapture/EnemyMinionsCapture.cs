using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.UI;

namespace EnemyMinionsCapture;

public class EnemyMinionsCaptureMod : Mod
{
}

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. It stages fixed scenes on a wooded
/// stretch of a fresh generated world with real armour, a believable inventory and real enemies,
/// lets the mod's own conversion and minion AI run, and saves the game backbuffer as PNGs.
/// Never packaged with the mod.
/// </summary>
public class EnemyMinionsCaptureSystem : ModSystem
{
    const string Prefix = "ENEMY_MINIONS_CAPTURE";
    const string CapturePlayerName = "Capture";

    static readonly string[] ShotFiles =
    {
        "charmed-patrol.png",
        "ranged-flyers.png",
        "master-charm.png",
        "celestial-squad.png",
        "charm-tiers.png",
        "too-strong.png",
        "lead-dungeon.png",
        "lead-jungle.png",
        "lead-bloodmoon.png",
    };

    // Shots taken by default; the lead candidates only run when CAPTURE_ONLY names them.
    const int DefaultShots = 6;

    // Share of the frame height above the ground line, which leaves only a few daylit tiles below it.
    const float GroundLine = 0.86f;
    const int ShotTimeout = 3600;

    bool active;
    bool done;
    string captureDir = "";
    int shotIndex = -1;
    int savedCount;
    readonly List<int> order = new();
    int siteX;
    int siteFloor;
    bool chamber;
    bool night;
    bool bloodMoon;
    float groundLine = GroundLine;
    int turnTick = -1;
    bool turned;
    int timer;
    bool waitingForSave;
    readonly List<string> unclear = new();
    int baseX;
    int groundY;
    Vector2 cameraFocus;
    float zoom = 3f;
    NPC target;
    readonly List<int> hostiles = new();
    int minionType;
    int shotType;
    int basicCharm;
    int greaterCharm;
    int masterCharm;
    int celestialCharm;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("ENEMY_MINIONS_CAPTURE") == "1";
        if (!active)
            return;
        captureDir = Environment.GetEnvironmentVariable("ENEMY_MINIONS_CAPTURE_DIR");
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");
        Directory.CreateDirectory(captureDir);
        string only = Environment.GetEnvironmentVariable("CAPTURE_ONLY");
        if (string.IsNullOrEmpty(only))
        {
            for (int i = 0; i < DefaultShots; i++) order.Add(i);
        }
        else
        {
            foreach (string name in only.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                int index = Array.IndexOf(ShotFiles, name.EndsWith(".png") ? name : name + ".png");
                if (index < 0)
                    throw new ArgumentException($"CAPTURE_ONLY names an unknown shot: {name}");
                order.Add(index);
            }
        }
        Main.OnPostDraw += OnPostDraw;
    }

    public override void Unload()
    {
        if (active)
            Main.OnPostDraw -= OnPostDraw;
    }

    public override void PostSetupContent()
    {
        if (!active || Main.dedServ)
            return;
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
            players = Path.Combine(Main.SavePath, "Players");
        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
            return;
        Directory.CreateDirectory(players);
        var player = new Player { name = CapturePlayerName, difficulty = 0, statLifeMax = 400, statLife = 400, statManaMax = 200, statMana = 200 };
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
            return;
        Mod mod = ModLoader.GetMod("EnemyMinions");
        minionType = mod.Find<ModNPC>("ConvertedMinion").Type;
        shotType = mod.Find<ModProjectile>("MinionShot").Type;
        basicCharm = mod.Find<ModItem>("ObedienceCharm").Type;
        greaterCharm = mod.Find<ModItem>("GreaterObedienceCharm").Type;
        masterCharm = mod.Find<ModItem>("MasterObedienceCharm").Type;
        celestialCharm = mod.Find<ModItem>("CelestialObedienceCharm").Type;
        FindForestSite();
        Mod.Logger.Info($"{Prefix} base=({baseX},{groundY})");
    }

    bool Staging => active && !done && !Main.dedServ && !Main.gameMenu && shotIndex >= 0;

    public override void ModifyScreenPosition()
    {
        // The game zooms about the screen centre, so the unzoomed view is centred on the focus.
        if (Staging)
            Main.screenPosition = (cameraFocus - new Vector2(Main.screenWidth, Main.screenHeight) / 2f).Floor();
    }

    public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
    {
        if (Staging)
            transform.Zoom = new Vector2(zoom);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        // A zero cursor scale draws no cursor, so the inventory can stay open with nothing pointing at it.
        if (Staging)
            Main.cursorScale = 0f;
    }

    public override void PostUpdateEverything()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || waitingForSave)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;
        if (shotIndex < 0)
        {
            StartShot(order[savedCount]);
            return;
        }
        Ambient(player);
        timer++;
        bool ready = false;
        switch (shotIndex)
        {
            case 0:
                if (timer == 5)
                    LeadScene(player);
                ready = timer > 5 && FightReady(player, 100f, 330f, 3);
                break;
            case 1:
                if (timer == 5)
                    RangedScene(player);
                ready = timer > 5 && FightReady(player, 110f, 340f, 2);
                break;
            case 2:
                if (timer == 5)
                    MasterScene(player);
                ready = timer >= 28 && MinionsPlaced(3);
                break;
            case 3:
                if (timer == 5)
                    CelestialScene(player);
                ready = timer > 5 && FightReady(player, 110f, 340f, 3);
                break;
            case 4:
                if (timer == 5)
                    TierScene(player);
                ready = timer >= 70 && MinionsPlaced(2) && Main.HoverItem.type == masterCharm;
                break;
            case 5:
                if (timer == 5)
                    TooStrongScene(player);
                ready = timer >= 40 && Enemy(NPCID.Mummy) != null;
                break;
            default:
                ready = LeadMoment(player);
                break;
        }
        if (ready)
            waitingForSave = true;
        else if (timer > ShotTimeout)
        {
            // Save the frame anyway so every image can be judged; the run fails at the end.
            unclear.Add(ShotFiles[shotIndex]);
            Mod.Logger.Warn($"{Prefix} UNCLEAR {ShotFiles[shotIndex]} never reached a clean composition");
            waitingForSave = true;
        }
    }

    void StartShot(int index)
    {
        shotIndex = index;
        timer = 0;
        target = null;
        hostiles.Clear();
        Main.hideUI = index < 4 || index >= DefaultShots;
        siteX = baseX;
        siteFloor = groundY;
        chamber = false;
        night = false;
        bloodMoon = false;
        groundLine = GroundLine;
        turnTick = -1;
        turned = false;
        Main.playerInventory = false;
        Main.chatMonitor.Clear();
        InGameNotificationsTracker.Clear();
        ClearEntities();
        Player player = Main.LocalPlayer;
        for (int i = 0; i < player.inventory.Length; i++) player.inventory[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.armor.Length; i++) player.armor[i].SetDefaults(ItemID.None);
        player.selectedItem = 0;
        player.direction = 1;
        FillBackpack(player);

        switch (index)
        {
            case 0:
                Wear(player, ItemID.SilverHelmet, ItemID.SilverChainmail, ItemID.SilverGreaves);
                player.inventory[0].SetDefaults(basicCharm);
                Frame(player, 3f, 120f);
                break;
            case 1:
                Wear(player, ItemID.SilverHelmet, ItemID.SilverChainmail, ItemID.SilverGreaves);
                player.inventory[0].SetDefaults(greaterCharm);
                Frame(player, 3f, 130f);
                break;
            case 2:
                Wear(player, ItemID.HallowedHeadgear, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                player.inventory[0].SetDefaults(masterCharm);
                Frame(player, 3f, 40f);
                break;
            case 3:
                Wear(player, ItemID.VortexHelmet, ItemID.VortexBreastplate, ItemID.VortexLeggings);
                player.inventory[0].SetDefaults(celestialCharm);
                Frame(player, 2.6f, 140f);
                break;
            case 4:
                Wear(player, ItemID.HallowedHeadgear, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                player.inventory[0].SetDefaults(masterCharm);
                player.inventory[40].SetDefaults(basicCharm);
                player.inventory[41].SetDefaults(greaterCharm);
                player.inventory[42].SetDefaults(masterCharm);
                player.inventory[43].SetDefaults(celestialCharm);
                Main.playerInventory = true;
                Frame(player, 3f, 120f);
                break;
            case 5:
                Wear(player, ItemID.SilverHelmet, ItemID.SilverChainmail, ItemID.SilverGreaves);
                player.inventory[0].SetDefaults(basicCharm);
                Frame(player, 3f, 90f);
                break;
            default:
                StageLead(player, index);
                break;
        }
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    /// <summary>Stands the player on the site and frames the shot so the ground sits low in the picture.</summary>
    void Frame(Player player, float shotZoom, float focusOffsetX)
    {
        zoom = shotZoom;
        player.position = new Vector2(siteX * 16f + 8f - player.width / 2f, siteFloor * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = player.fallStart2 = (int)(player.position.Y / 16f);
        cameraFocus = new Vector2(player.Center.X + focusOffsetX, siteFloor * 16f - (groundLine - 0.5f) * Main.screenHeight / zoom);
    }

    void Ambient(Player player)
    {
        Main.dayTime = !night;
        Main.dayRate = 0.0;
        Main.time = 16200.0;
        Main.bloodMoon = bloodMoon;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        if (Main.raining)
            Main.StopRain();
        player.statLife = player.statLifeMax2;
        player.statMana = player.statManaMax2;
        player.immune = true;
        player.immuneNoBlink = true;
        player.immuneTime = 2;
        foreach (CombatText text in Main.combatText) text.active = false;
        foreach (PopupText text in Main.popupText) text.active = false;
        // Keep the scene to the enemies staged here: no natural spawns wander in, and nothing dies.
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active)
                continue;
            if (npc.type == minionType)
            {
                npc.life = npc.lifeMax;
                continue;
            }
            if (!hostiles.Contains(i))
                npc.active = false;
            else
                npc.life = npc.lifeMax;
        }
    }

    void FillBackpack(Player player)
    {
        int[] stuff =
        {
            ItemID.SilverBroadsword, ItemID.SilverPickaxe, ItemID.SilverAxe, ItemID.Torch, ItemID.LesserHealingPotion,
            ItemID.Rope, ItemID.Cobweb, ItemID.Gel, ItemID.Bone, ItemID.FallenStar,
        };
        int[] stacks = { 1, 1, 1, 38, 6, 50, 14, 22, 17, 4 };
        for (int i = 1; i < stuff.Length; i++)
        {
            player.inventory[i].SetDefaults(stuff[i - 1]);
            player.inventory[i].stack = stacks[i - 1];
        }
        int[] more =
        {
            ItemID.Wood, ItemID.StoneBlock, ItemID.IronBar, ItemID.GoldBar, ItemID.Silk, ItemID.HallowedBar,
            ItemID.CrystalShard, ItemID.SoulofLight, ItemID.SoulofNight, ItemID.Mushroom, ItemID.Lens, ItemID.Chain,
            ItemID.WoodenArrow, ItemID.HealingPotion, ItemID.Acorn,
        };
        int[] moreStacks = { 250, 180, 24, 12, 9, 14, 11, 7, 6, 8, 5, 4, 220, 10, 30 };
        for (int i = 0; i < more.Length; i++)
        {
            player.inventory[10 + i].SetDefaults(more[i]);
            player.inventory[10 + i].stack = moreStacks[i];
        }
        player.inventory[44].SetDefaults(ItemID.ObsidianSkull);
        player.inventory[45].SetDefaults(ItemID.WaterWalkingBoots);
        player.inventory[46].SetDefaults(ItemID.Shackle);
        player.inventory[47].SetDefaults(ItemID.Aglet);
        player.inventory[48].SetDefaults(ItemID.MagicMirror);
        player.inventory[49].SetDefaults(ItemID.RecallPotion);
        player.inventory[49].stack = 3;
    }

    // Scenes: each converts real enemies with the mod's own charm code and lets the minion AI run.

    void LeadScene(Player player)
    {
        SpawnEnemy(player, -70f, NPCID.Zombie);
        SpawnEnemy(player, 70f, NPCID.GoblinArcher);
        SpawnEnemy(player, 20f, NPCID.DemonEye, -80f);
        Convert(player, 0, 3);
        target = SpawnHostile(player, 250f, NPCID.Zombie);
    }

    void RangedScene(Player player)
    {
        SpawnEnemy(player, 80f, NPCID.SkeletonArcher);
        SpawnEnemy(player, 40f, NPCID.Hornet, -80f);
        Convert(player, 1, 2);
        target = SpawnHostile(player, 290f, NPCID.Zombie);
    }

    void MasterScene(Player player)
    {
        SpawnEnemy(player, -120f, NPCID.BlueArmoredBones);
        SpawnEnemy(player, 90f, NPCID.Lihzahrd);
        SpawnEnemy(player, 20f, NPCID.DungeonSpirit, -70f);
        Convert(player, 2, 3);
    }

    void CelestialScene(Player player)
    {
        SpawnEnemy(player, -100f, NPCID.SolarSolenian);
        SpawnEnemy(player, 90f, NPCID.VortexRifleman);
        SpawnEnemy(player, 30f, NPCID.NebulaHeadcrab, -80f);
        Convert(player, 3, 3);
        target = SpawnHostile(player, 300f, NPCID.Zombie);
    }

    void TierScene(Player player)
    {
        SpawnEnemy(player, 70f, NPCID.Zombie);
        SpawnEnemy(player, 110f, NPCID.GoblinArcher);
        Convert(player, 2, 2);
    }

    void TooStrongScene(Player player)
    {
        SpawnHostile(player, 110f, NPCID.Mummy);
        Convert(player, 0, 0, showFailure: true);
    }

    // Lead candidates: one clear moment of an enemy being turned. The player and two charmed allies stand
    // on the left facing hostile enemies on the right, and the frame is taken a few ticks after a third
    // enemy is charmed so its charm burst is still bright. Each candidate builds its own small stage.

    readonly record struct Actor(int Type, float Dx, float Dy = float.NaN);

    static readonly Actor[] DungeonAllies = { new(NPCID.DarkCaster, -100f), new(NPCID.BoneThrowingSkeleton, -50f) };
    static readonly Actor[] JungleAllies = { new(NPCID.Hornet, -95f, -70f), new(NPCID.GiantTortoise, -55f) };
    static readonly Actor[] BloodMoonAllies = { new(NPCID.Zombie, -100f), new(NPCID.BaldZombie, -55f) };

    void StageLead(Player player, int index)
    {
        Wear(player, ItemID.HallowedHeadgear, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
        player.inventory[0].SetDefaults(masterCharm);
        for (int i = 0; i < Player.MaxBuffs; i++) player.DelBuff(0);
        player.AddBuff(BuffID.Shine, 60 * 60 * 30);
        switch (ShotFiles[index])
        {
            case "lead-dungeon.png":
                BuildDungeon(baseX - 45, groundY + 48);
                Frame(player, 3.8f, 100f);
                break;
            case "lead-jungle.png":
                BuildJungle(baseX + 45, groundY + 48);
                Frame(player, 3.8f, 100f);
                break;
            default:
                BuildBloodMoonNight();
                Frame(player, 3.8f, 100f);
                break;
        }
    }

    Actor[] LeadAllies() => ShotFiles[shotIndex] switch
    {
        "lead-dungeon.png" => DungeonAllies,
        "lead-jungle.png" => JungleAllies,
        _ => BloodMoonAllies,
    };

    Actor LeadTurning() => ShotFiles[shotIndex] switch
    {
        "lead-dungeon.png" => new Actor(NPCID.BlueArmoredBones, 60f),
        "lead-jungle.png" => new Actor(NPCID.Lihzahrd, 60f),
        _ => new Actor(NPCID.BloodZombie, 60f),
    };

    Actor[] LeadHostiles() => ShotFiles[shotIndex] switch
    {
        "lead-dungeon.png" => new Actor[] { new(NPCID.AngryBones, 190f), new(NPCID.AngryBonesBig, 245f) },
        "lead-jungle.png" => new Actor[] { new(NPCID.Derpling, 190f), new(NPCID.Derpling, 245f) },
        _ => new Actor[] { new(NPCID.Zombie, 190f), new(NPCID.EyeballFlyingFish, 235f, -45f) },
    };

    bool LeadMoment(Player player)
    {
        if (timer < 5)
            return false;
        if (timer == 5)
        {
            foreach (Actor ally in LeadAllies())
                SpawnEnemy(player, ally.Dx, ally.Type, ally.Dy);
            Convert(player, 2, LeadAllies().Length);
            return false;
        }
        if (!turned)
        {
            if (timer < 45 || !MinionsPlaced(2))
                return false;
            turned = true;
            turnTick = timer;
            Actor turning = LeadTurning();
            SpawnEnemy(player, turning.Dx, turning.Type, turning.Dy);
            Convert(player, 2, 1);
            foreach (Actor hostile in LeadHostiles())
            {
                NPC npc = SpawnHostile(player, hostile.Dx, hostile.Type, hostile.Dy);
                npc.direction = npc.spriteDirection = -1;
            }
            Item charm = player.HeldItem;
            player.itemAnimation = player.itemAnimationMax = Math.Max(charm.useAnimation, 20);
            player.itemTime = player.itemTimeMax = Math.Max(charm.useTime, 20);
            return false;
        }
        if (timer < turnTick + 7 || !MinionsPlaced(LeadAllies().Length + 1))
            return false;
        foreach (int index in hostiles)
        {
            NPC npc = Main.npc[index];
            if (!npc.active || !InFrame(npc.Center, 12f) || (!npc.noGravity && npc.velocity.Y != 0f))
                return false;
        }
        return true;
    }

    NPC SpawnHostile(Player player, float dx, int type, float dy)
    {
        int index = Spawn(player, dx, type, dy);
        hostiles.Add(index);
        NPC npc = Main.npc[index];
        npc.lifeMax = npc.life = 2000;
        return npc;
    }

    /// <summary>A hollowed room in solid ground: wide enough that the frame never shows its end.</summary>
    void BuildChamber(int centerX, int floor, ushort tile, ushort floorTile, ushort ceilingTile, ushort wall)
    {
        const int half = 38;
        const int height = 17;
        const int pad = 4;
        siteX = centerX;
        siteFloor = floor;
        chamber = true;
        groundLine = 0.9f;
        for (int x = centerX - half - pad; x <= centerX + half + pad; x++)
        {
            for (int y = floor - height - pad; y <= floor + pad; y++)
            {
                Tile t = Main.tile[x, y];
                t.ClearEverything();
                t.HasTile = true;
                t.TileType = y == floor ? floorTile : y == floor - height - 1 ? ceilingTile : tile;
                t.WallType = wall;
                bool inside = Math.Abs(x - centerX) <= half && y >= floor - height && y < floor;
                if (inside)
                    t.HasTile = false;
            }
        }
        for (int x = centerX - half - pad; x <= centerX + half + pad; x++)
        {
            for (int y = floor - height - pad; y <= floor + pad; y++)
                WorldGen.SquareTileFrame(x, y, false);
        }
    }

    void PlaceWallTorches(int centerX, int floor, int style)
    {
        for (int x = centerX - 34, n = 0; x <= centerX + 34; x += 3, n++)
            WorldGen.PlaceTile(x, floor - (n % 3 == 0 ? 5 : n % 3 == 1 ? 8 : 12), TileID.Torches, true, true, -1, style);
    }

    void BuildDungeon(int centerX, int floor)
    {
        BuildChamber(centerX, floor, TileID.BlueDungeonBrick, TileID.BlueDungeonBrick, TileID.BlueDungeonBrick, WallID.BlueDungeonUnsafe);
        PlaceWallTorches(centerX, floor, 0);
    }

    void BuildJungle(int centerX, int floor)
    {
        BuildChamber(centerX, floor, TileID.Mud, TileID.JungleGrass, TileID.JungleGrass, WallID.JungleUnsafe);
        PlaceWallTorches(centerX, floor, 0);
        for (int x = centerX - 36; x <= centerX + 36; x += 3)
        {
            if (WorldGen.genRand.Next(3) == 0)
                continue;
            int length = WorldGen.genRand.Next(2, 7);
            for (int dy = 0; dy < length; dy++)
            {
                Tile t = Main.tile[x, floor - 17 + dy];
                t.HasTile = true;
                t.TileType = TileID.JungleVines;
            }
            WorldGen.SquareTileFrame(x, floor - 17, false);
        }
        for (int x = centerX - 36; x <= centerX + 36; x += 2)
            WorldGen.PlaceTile(x, floor - 1, TileID.JunglePlants, true, false, -1, WorldGen.genRand.Next(8));
    }

    void BuildBloodMoonNight()
    {
        night = true;
        bloodMoon = true;
        WorldGen.PlaceObject(baseX - 8, SurfaceY(baseX - 8) - 1, TileID.Campfire, true, 0);
        foreach (int dx in new[] { -16, 4, 8, 15, 22, 28 })
            WorldGen.PlaceTile(baseX + dx, SurfaceY(baseX + dx) - 1, TileID.Torches, true, true, -1, 0);
    }

    int Convert(Player player, int tier, int expected, bool showFailure = false)
    {
        // A charm of the first tiers takes one enemy per use, so use it until the wanted enemies are charmed.
        int converted = 0;
        for (int use = 0; use < Math.Max(expected, 1) && (converted < expected || use == 0); use++)
            converted += ConvertCharm(player, tier, showFailure);
        Mod.Logger.Info($"{Prefix} converted={converted} minions={CountMinions()}");
        if (converted != expected)
            Fail($"{ShotFiles[shotIndex]} converted {converted} of {expected} enemies");
        return converted;
    }

    // The tier shot keeps the tooltip on the Master charm in the bottom inventory row.
    public override void PostUpdateInput()
    {
        if (!Staging || shotIndex != 4)
            return;
        // Slot centres: hotbar at (41, 41), 43.6 px apart in the default 0.85 inventory scale at the config UI scale.
        Main.mouseX = 41 + (int)(43.6f * 2);
        Main.mouseY = 41 + (int)(43.6f * 4);
        Terraria.GameInput.PlayerInput.MouseX = Main.mouseX;
        Terraria.GameInput.PlayerInput.MouseY = Main.mouseY;
    }

    /// <summary>True once the fight is composed: minions in frame and grounded, the hostile ahead, a shot flying.</summary>
    bool FightReady(Player player, float minOffset, float maxOffset, int minions)
    {
        if (!MinionsPlaced(minions) || target == null || !target.active)
            return false;
        float offset = target.Center.X - player.Center.X;
        if (offset < minOffset || offset > maxOffset || !InFrame(target.Center, 24f) || target.velocity.Y != 0f)
            return false;
        foreach (Projectile shot in Main.projectile)
        {
            if (shot.active && shot.type == shotType && InFrame(shot.Center, 0f) && Vector2.Distance(shot.Center, player.Center) > 40f)
                return true;
        }
        return false;
    }

    /// <summary>True when the wanted minions all stand in frame, walkers on the ground.</summary>
    bool MinionsPlaced(int wanted)
    {
        int count = 0;
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != minionType)
                continue;
            if (!InFrame(npc.Center, 24f))
                return false;
            if (!npc.noTileCollide && npc.velocity.Y != 0f)
                return false;
            count++;
        }
        return count >= wanted;
    }

    NPC Enemy(int type)
    {
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && npc.type == type && InFrame(npc.Center, 24f))
                return npc;
        }
        return null;
    }

    bool InFrame(Vector2 point, float margin)
    {
        Vector2 offset = point - cameraFocus;
        return Math.Abs(offset.X) <= Main.screenWidth / 2f / zoom - margin && Math.Abs(offset.Y) <= Main.screenHeight / 2f / zoom - margin;
    }

    int SurfaceY(int x)
    {
        for (int y = chamber ? siteFloor - 6 : siteFloor - 40; y < siteFloor + 40; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                return y;
        }
        return siteFloor;
    }

    int Spawn(Player player, float dx, int type, float dy)
    {
        float x = player.Center.X + dx;
        bool flying = !float.IsNaN(dy);
        float y = flying ? player.Center.Y + dy : SurfaceY((int)(x / 16f)) * 16f;
        int index = NPC.NewNPC(new EntitySource_Misc("capture"), (int)x, (int)y, type);
        if (index < 0 || index >= Main.maxNPCs)
        {
            Fail($"enemy {type} did not spawn");
            return 0;
        }
        NPC npc = Main.npc[index];
        if (!flying)
        {
            npc.position.Y = SurfaceY((int)(x / 16f)) * 16f - npc.height;
            npc.velocity = Vector2.Zero;
        }
        return index;
    }

    void SpawnEnemy(Player player, float dx, int type, float dy = float.NaN)
    {
        hostiles.Add(Spawn(player, dx, type, dy));
    }

    NPC SpawnHostile(Player player, float dx, int type)
    {
        int index = Spawn(player, dx, type, float.NaN);
        hostiles.Add(index);
        NPC npc = Main.npc[index];
        npc.lifeMax = npc.life = 2000;
        return npc;
    }

    int ConvertCharm(Player player, int tier, bool showFailure)
    {
        Mod mod = ModLoader.GetMod("EnemyMinions");
        Assembly assembly = mod.GetType().Assembly;
        Type conversionType = assembly.GetType("EnemyMinions.Common.ConversionSystem");
        Type tierType = assembly.GetType("EnemyMinions.Common.CharmTier");
        MethodInfo method = conversionType.GetMethod("ConvertWithCharm", BindingFlags.Public | BindingFlags.Static);
        object[] args = { player, Enum.ToObject(tierType, tier), null };
        int converted = (int)method.Invoke(null, args);
        if (showFailure && converted == 0)
            conversionType.GetMethod("ShowFailure", BindingFlags.Public | BindingFlags.Static).Invoke(null, new[] { args[2] });
        return converted;
    }

    int CountMinions()
    {
        int count = 0;
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && npc.type == minionType)
                count++;
        }
        return count;
    }

    static void Wear(Player player, int helmet, int body, int legs)
    {
        player.armor[0].SetDefaults(helmet);
        player.armor[1].SetDefaults(body);
        player.armor[2].SetDefaults(legs);
        player.armor[3].SetDefaults(ItemID.Aglet);
        player.armor[4].SetDefaults(ItemID.Shackle);
    }

    static void ClearEntities()
    {
        foreach (NPC npc in Main.npc) npc.active = false;
        foreach (Item item in Main.item) item.active = false;
        foreach (Projectile projectile in Main.projectile) projectile.active = false;
        foreach (Gore gore in Main.gore) gore.active = false;
        foreach (Dust dust in Main.dust) dust.active = false;
    }

    /// <summary>Picks the flattest stretch of natural, wooded grassland near spawn.</summary>
    void FindForestSite()
    {
        const int reach = 26;
        const int core = 14;
        int left = Math.Max(200, Main.spawnTileX - 800);
        int right = Math.Min(Main.maxTilesX - 200, Main.spawnTileX + 800);
        var surface = new int[right - left + 1];
        for (int x = left; x <= right; x++)
            surface[x - left] = GrassSurface(x);
        int best = int.MinValue;
        for (int x = left + reach; x <= right - reach; x++)
        {
            int trees = 0;
            int coreLow = int.MaxValue, coreHigh = 0, low = int.MaxValue, high = 0;
            bool grass = true;
            for (int dx = -reach; dx <= reach && grass; dx++)
            {
                int y = surface[x + dx - left];
                grass = y > 0;
                low = Math.Min(low, y);
                high = Math.Max(high, y);
                if (Math.Abs(dx) <= core)
                {
                    coreLow = Math.Min(coreLow, y);
                    coreHigh = Math.Max(coreHigh, y);
                }
                if (grass && Main.tile[x + dx, y - 1].HasTile && Main.tile[x + dx, y - 1].TileType == TileID.Trees)
                    trees++;
            }
            int score = trees * 2 - (coreHigh - coreLow) * 6 - (high - low);
            if (!grass || score <= best)
                continue;
            best = score;
            baseX = x;
            groundY = surface[x - left];
        }
        if (best == int.MinValue)
            Fail("no wooded grassland near spawn");
    }

    /// <summary>The y of open-air grass in a column, or 0 when the surface there is anything else.</summary>
    static int GrassSurface(int x)
    {
        for (int y = Main.spawnTileY - 60; y < Main.spawnTileY + 60; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0 || tile.WallType != WallID.None)
                return 0;
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                return tile.TileType == TileID.Grass ? y : 0;
        }
        return 0;
    }

    void OnPostDraw(GameTime gameTime)
    {
        if (!waitingForSave || done)
            return;
        string name = ShotFiles[shotIndex];
        try
        {
            SaveScreenshot(Path.Combine(captureDir, name));
        }
        catch (Exception exception)
        {
            Fail($"could not save {name}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {name}");
        waitingForSave = false;
        shotIndex = -1;
        if (++savedCount < order.Count)
            return;
        if (unclear.Count > 0)
        {
            Fail("unclear compositions: " + string.Join(", ", unclear));
            return;
        }
        done = true;
        Mod.Logger.Info($"{Prefix} DONE");
        Main.instance.Exit();
    }

    void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        var data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using var texture = new Texture2D(graphics, width, height);
        texture.SetData(data);
        using FileStream stream = File.Create(path);
        texture.SaveAsPng(stream, width, height);
    }

    void Fail(string message)
    {
        Mod.Logger.Error($"{Prefix} FAIL {message}");
        done = true;
        Main.instance.Exit();
    }
}
