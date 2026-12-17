using System;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace EnemyMinionsCapture;

public class EnemyMinionsCaptureMod : Mod
{
}

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. It stages fixed scenes in a fresh
/// generated world with real silver armour, inventory and enemies, lets the mod's own conversion
/// and minion AI run, and saves the game backbuffer as PNGs. Never packaged with the mod.
/// </summary>
public class EnemyMinionsCaptureSystem : ModSystem
{
    const string Prefix = "ENEMY_MINIONS_CAPTURE";
    const string CapturePlayerName = "Capture";

    static readonly string[] ShotFiles =
    {
        "charmed-patrol.png",
        "ranged-flyers.png",
        "charm-tiers.png",
        "master-charm.png",
        "celestial-squad.png",
        "too-strong.png",
        "config.png",
    };

    bool active;
    bool done;
    string captureDir = "";
    int shotIndex = -1;
    int savedCount;
    int phase;
    int timer;
    bool waitingForSave;
    string pendingFile = "";
    int drawTimer;
    int baseX;
    int groundY;
    Vector2 cameraFocus;
    bool hasCameraFocus;
    int minionType;
    int shotType;
    int basicCharm;
    int greaterCharm;
    int masterCharm;
    int celestialCharm;
    int targetLifeBefore;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("ENEMY_MINIONS_CAPTURE") == "1";
        if (!active)
            return;
        captureDir = Environment.GetEnvironmentVariable("ENEMY_MINIONS_CAPTURE_DIR");
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");
        Directory.CreateDirectory(captureDir);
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
        Player player = new();
        player.name = CapturePlayerName;
        player.difficulty = 0;
        player.statLifeMax = 120;
        player.statLife = 120;
        player.statManaMax = 20;
        player.statMana = 20;
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
            return;
        done = false;
        savedCount = 0;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        hasCameraFocus = false;
    }

    public override void ModifyScreenPosition()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || !hasCameraFocus)
            return;
        Main.screenPosition = cameraFocus - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
    }

    public override void PostUpdateEverything()
    {
        if (!active || done || Main.dedServ || Main.gameMenu)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;
        if (shotIndex < 0)
        {
            if (savedCount >= ShotFiles.Length)
                return;
            StartShot(savedCount);
            return;
        }
        player.statLife = player.statLifeMax;
        player.statMana = player.statManaMax;
        player.immune = true;
        player.immuneTime = 60;
        ApplyAmbientState();
        timer++;
        switch (shotIndex)
        {
            case 0:
                UpdateLeadShot();
                break;
            case 1:
                UpdateRangedShot();
                break;
            case 2:
                UpdateTierShot();
                break;
            case 3:
                UpdateMasterShot();
                break;
            case 4:
                UpdateCelestialShot();
                break;
            case 5:
                UpdateTooStrongShot();
                break;
            default:
                UpdateConfigShot();
                break;
        }
    }

    void StartShot(int index)
    {
        shotIndex = index;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        Main.playerInventory = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        Main.mouseX = 5;
        Main.mouseY = Main.screenHeight - 5;
        PlayerInput.MouseX = Main.mouseX;
        PlayerInput.MouseY = Main.mouseY;
        ClearClutter();
        Player player = Main.LocalPlayer;
        ResetPlayer(player);
        Mod mod = ModLoader.GetMod("EnemyMinions");
        if (mod == null)
        {
            Fail("EnemyMinions mod not loaded");
            return;
        }
        minionType = mod.Find<ModNPC>("ConvertedMinion").Type;
        shotType = mod.Find<ModProjectile>("MinionShot").Type;
        basicCharm = mod.Find<ModItem>("ObedienceCharm").Type;
        greaterCharm = mod.Find<ModItem>("GreaterObedienceCharm").Type;
        masterCharm = mod.Find<ModItem>("MasterObedienceCharm").Type;
        celestialCharm = mod.Find<ModItem>("CelestialObedienceCharm").Type;

        Main.dayTime = true;
        Main.time = 16200.0;
        Main.dayRate = 0.0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.cloudAlpha = 0f;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.GameZoomTarget = 2f;

        int flatStart = baseX;
        int flatLength = FindLongestFlatRun(out flatStart);
        baseX = flatStart + flatLength / 2;
        groundY = FindGroundY(baseX);
        Mod.Logger.Info($"{Prefix} flat run at {flatStart}..{flatStart + flatLength - 1} groundY={groundY}");
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = (int)(player.position.Y / 16f);
        player.fallStart2 = player.fallStart;

        switch (index)
        {
            case 0:
                StageLeadShot(player);
                break;
            case 1:
                StageRangedShot(player);
                break;
            case 2:
                StageTierShot(player);
                break;
            case 3:
                StageMasterShot(player);
                break;
            case 4:
                StageCelestialShot(player);
                break;
            case 5:
                StageTooStrongShot(player);
                break;
            default:
                StageConfigShot(player);
                break;
        }
        hasCameraFocus = true;
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]} player={player.Center} groundY={groundY}");
    }

    int FindGroundY(int x)
    {
        int start = Math.Clamp(Main.spawnTileY - 30, 40, Main.maxTilesY - 60);
        for (int y = start; y < Main.maxTilesY - 40; y++)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile)
                continue;
            if (tile.TileType == TileID.Grass
                || tile.TileType == TileID.Dirt
                || tile.TileType == TileID.Stone
                || tile.TileType == TileID.Sand
                || tile.TileType == TileID.SnowBlock)
            {
                return y;
            }
        }
        return Math.Clamp(Main.spawnTileY, 60, Main.maxTilesY - 60);
    }

    int FindLongestFlatRun(out int bestStart)
    {
        int left = Math.Max(60, Main.spawnTileX - 70);
        int right = Math.Min(Main.maxTilesX - 60, Main.spawnTileX + 70);
        bestStart = Main.spawnTileX;
        int bestLength = 0;
        int runStart = left;
        int runY = FindGroundY(left);
        for (int x = left + 1; x <= right + 1; x++)
        {
            int y = x <= right ? FindGroundY(x) : int.MinValue;
            if (y == runY && x <= right)
                continue;
            int length = x - runStart;
            if (length > bestLength)
            {
                bestLength = length;
                bestStart = runStart;
            }
            runStart = x;
            runY = y;
        }
        return Math.Max(1, bestLength);
    }

    void StageLeadShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(basicCharm);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(135f, -40f);
        phase = 0;
    }

    void UpdateLeadShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, -130f, NPCID.Zombie);
            SpawnEnemy(player, 120f, NPCID.GoblinArcher);
            SpawnEnemy(player, 70f, NPCID.DemonEye, -90f);
            int converted = 0;
            for (int i = 0; i < 3; i++)
                converted += ConvertCharm(player, 0);
            Mod.Logger.Info($"{Prefix} lead converted={converted} minions={CountMinions()}");
            if (converted != 3)
            {
                Fail($"lead scene converted {converted} of 3 enemies");
                return;
            }
            NPC target = SpawnEnemy(player, 260f, NPCID.Zombie);
            if (target == null)
            {
                Fail("lead target did not spawn");
                return;
            }
            target.lifeMax = 360;
            target.life = 360;
            targetLifeBefore = target.life;
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 12)
        {
            Projectile shot = FindShot();
            if (shot == null)
            {
                if (timer > 240)
                    Fail($"lead scene saw no minion shot or damage (minions={CountMinions()})");
                return;
            }
            Mod.Logger.Info($"{Prefix} lead shot active at timer={timer} pos={shot.Center}");
            phase = 2;
            timer = 0;
            return;
        }
        if (phase == 2 && timer >= 1)
        {
            RequestSave();
        }
    }

    void StageRangedShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(greaterCharm);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(150f, -55f);
        phase = 0;
    }

    void UpdateRangedShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, 90f, NPCID.SkeletonArcher);
            SpawnEnemy(player, 50f, NPCID.Hornet, -96f);
            int converted = 0;
            for (int i = 0; i < 2; i++)
                converted += ConvertCharm(player, 1);
            Mod.Logger.Info($"{Prefix} ranged converted={converted} minions={CountMinions()}");
            if (converted != 2)
            {
                Fail($"ranged scene converted {converted} of 2 enemies");
                return;
            }
            NPC target = SpawnEnemy(player, 285f, NPCID.Zombie);
            if (target == null)
            {
                Fail("ranged target did not spawn");
                return;
            }
            target.lifeMax = 420;
            target.life = 420;
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 8)
        {
            Projectile shot = FindShot();
            if (shot == null)
            {
                if (timer > 240)
                    Fail($"ranged scene saw no minion shot (minions={CountMinions()}, flying={CountFlyingMinions()})");
                return;
            }
            Mod.Logger.Info($"{Prefix} ranged shot active at timer={timer} flying={CountFlyingMinions()}");
            phase = 2;
            timer = 0;
            return;
        }
        if (phase == 2 && timer >= 1)
            RequestSave();
    }

    void StageTierShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(celestialCharm);
        player.inventory[1].SetDefaults(masterCharm);
        player.inventory[2].SetDefaults(greaterCharm);
        player.inventory[3].SetDefaults(basicCharm);
        player.inventory[4].SetDefaults(ItemID.SilverBroadsword);
        player.inventory[5].SetDefaults(ItemID.SilverPickaxe);
        player.inventory[6].SetDefaults(ItemID.Torch);
        player.inventory[6].stack = 42;
        player.inventory[7].SetDefaults(ItemID.FragmentVortex);
        player.inventory[7].stack = 4;
        player.inventory[8].SetDefaults(ItemID.FragmentSolar);
        player.inventory[8].stack = 4;
        player.inventory[9].SetDefaults(ItemID.FragmentNebula);
        player.inventory[9].stack = 4;
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(120f, -55f);
        phase = 0;
    }

    void UpdateTierShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, -110f, NPCID.Zombie);
            SpawnEnemy(player, 130f, NPCID.SkeletonArcher);
            int converted = ConvertCharm(player, 2);
            Mod.Logger.Info($"{Prefix} tier converted={converted} minions={CountMinions()}");
            if (converted != 2)
            {
                Fail($"tier scene converted {converted} of 2 enemies");
                return;
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 35)
        {
            Main.playerInventory = true;
            Main.mouseX = 42;
            Main.mouseY = 42;
            PlayerInput.MouseX = Main.mouseX;
            PlayerInput.MouseY = Main.mouseY;
            phase = 2;
            timer = 0;
            return;
        }
        if (phase == 2 && timer >= 25)
            RequestSave();
    }

    void StageMasterShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(masterCharm);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(120f, -35f);
        phase = 0;
    }

    void UpdateMasterShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, -150f, NPCID.Zombie);
            SpawnEnemy(player, 110f, NPCID.Zombie);
            SpawnEnemy(player, 180f, NPCID.SkeletonArcher);
            int converted = ConvertCharm(player, 2);
            Mod.Logger.Info($"{Prefix} master converted={converted} minions={CountMinions()}");
            if (converted != 3)
            {
                Fail($"master scene converted {converted} of 3 enemies");
                return;
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 8)
            RequestSave();
    }

    void StageConfigShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(masterCharm);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(0f, -40f);
        phase = 0;
    }

    void UpdateConfigShot()
    {
        if (phase == 0 && timer >= 45)
        {
            ModConfig config = GetConfig();
            if (config == null)
            {
                Fail("EnemyMinions config not found");
                return;
            }
            config.Open(null, null, true, false);
            Mod.Logger.Info($"{Prefix} opened config UI");
            drawTimer = 0;
            phase = 1;
            timer = 0;
        }
    }

    void StageCelestialShot(Player player)
    {
        GiveStandardInventory(player);
        player.inventory[0].SetDefaults(celestialCharm);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(140f, -55f);
        phase = 0;
    }

    void UpdateCelestialShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, -120f, NPCID.SolarSolenian);
            SpawnEnemy(player, 100f, NPCID.VortexRifleman);
            SpawnEnemy(player, 60f, NPCID.NebulaHeadcrab, -90f);
            int converted = ConvertCharm(player, 3);
            Mod.Logger.Info($"{Prefix} celestial converted={converted} minions={CountMinions()}");
            if (converted != 3)
            {
                Fail($"celestial scene converted {converted} of 3 enemies");
                return;
            }
            NPC target = SpawnEnemy(player, 280f, NPCID.Zombie);
            if (target == null)
            {
                Fail("celestial target did not spawn");
                return;
            }
            target.lifeMax = 2000;
            target.life = 2000;
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 8)
        {
            if (FindShot() == null)
            {
                if (timer > 240)
                    Fail($"celestial scene saw no minion shot (minions={CountMinions()})");
                return;
            }
            phase = 2;
            timer = 0;
            return;
        }
        if (phase == 2 && timer >= 1)
            RequestSave();
    }

    void StageTooStrongShot(Player player)
    {
        GiveStandardInventory(player);
        player.selectedItem = 0;
        cameraFocus = player.Center + new Vector2(60f, -40f);
        phase = 0;
    }

    void UpdateTooStrongShot()
    {
        Player player = Main.LocalPlayer;
        if (phase == 0 && timer >= 30)
        {
            ArmSilver(player);
            SpawnEnemy(player, 110f, NPCID.SkeletonArcher);
            int converted = ConvertCharm(player, 0, showFailure: true);
            if (converted != 0)
            {
                Fail("the basic charm charmed a Hardmode skeleton archer");
                return;
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 20)
            RequestSave();
    }

    void RequestSave()
    {
        if (waitingForSave)
            return;
        waitingForSave = true;
        pendingFile = ShotFiles[shotIndex];
    }

    void OnPostDraw(GameTime gameTime)
    {
        if (!active || done || Main.dedServ)
            return;
        int configShot = ShotFiles.Length - 1;
        if (shotIndex == configShot && phase == 1)
        {
            drawTimer++;
            if (drawTimer >= 40)
            {
                phase = 2;
                pendingFile = ShotFiles[configShot];
                waitingForSave = true;
            }
        }
        if (!waitingForSave)
            return;
        waitingForSave = false;
        string path = Path.Combine(captureDir, pendingFile);
        try
        {
            SaveScreenshot(path);
            Mod.Logger.Info($"{Prefix} CAMERA {pendingFile} zoom={Main.GameViewMatrix.Zoom} target={Main.GameZoomTarget} screen={Main.screenWidth}x{Main.screenHeight} pos={Main.screenPosition} focus={cameraFocus}");
        }
        catch (Exception exception)
        {
            Fail($"could not save {pendingFile}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {pendingFile}");
        savedCount++;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        if (savedCount >= ShotFiles.Length)
        {
            done = true;
            Mod.Logger.Info($"{Prefix} DONE");
            Main.instance.Exit();
        }
    }

    void GiveStandardInventory(Player player)
    {
        ClearInventory(player);
        player.inventory[0].SetDefaults(basicCharm);
        player.inventory[1].SetDefaults(ItemID.SilverBroadsword);
        player.inventory[2].SetDefaults(ItemID.SilverPickaxe);
        player.inventory[3].SetDefaults(ItemID.Torch);
        player.inventory[3].stack = 38;
        player.inventory[4].SetDefaults(ItemID.LesserHealingPotion);
        player.inventory[4].stack = 6;
        player.inventory[5].SetDefaults(ItemID.Rope);
        player.inventory[5].stack = 50;
        player.inventory[6].SetDefaults(ItemID.Cobweb);
        player.inventory[6].stack = 14;
        player.inventory[7].SetDefaults(ItemID.Gel);
        player.inventory[7].stack = 22;
        player.inventory[8].SetDefaults(ItemID.Bone);
        player.inventory[8].stack = 17;
        player.inventory[9].SetDefaults(ItemID.FallenStar);
        player.inventory[9].stack = 4;
        player.selectedItem = 0;
    }

    void ArmSilver(Player player)
    {
        player.armor[0].SetDefaults(ItemID.SilverHelmet);
        player.armor[1].SetDefaults(ItemID.SilverChainmail);
        player.armor[2].SetDefaults(ItemID.SilverGreaves);
        player.armor[3].SetDefaults(ItemID.Aglet);
        player.armor[4].SetDefaults(ItemID.Shackle);
        player.statLifeMax = 120;
        player.statLife = 120;
    }

    void ClearInventory(Player player)
    {
        for (int i = 0; i < player.inventory.Length; i++)
            player.inventory[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.armor.Length; i++)
            player.armor[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.dye.Length; i++)
            player.dye[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.miscEquips.Length; i++)
        {
            player.miscEquips[i].SetDefaults(ItemID.None);
            player.miscDyes[i].SetDefaults(ItemID.None);
        }
    }

    void ResetPlayer(Player player)
    {
        ClearInventory(player);
        player.selectedItem = 0;
        player.itemAnimation = 0;
        player.itemTime = 0;
        player.statLifeMax = 120;
        player.statLife = 120;
        player.statManaMax = 20;
        player.statMana = 20;
        player.velocity = Vector2.Zero;
        player.direction = 1;
        player.dead = false;
        player.noItems = false;
        player.stealth = 0f;
        player.head = 0;
        player.body = 0;
        player.legs = 0;
    }

    void ApplyAmbientState()
    {
        Main.dayTime = true;
        Main.time = 16200.0;
        Main.dayRate = 0.0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.cloudAlpha = 0f;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.GameZoomTarget = 2f;
    }

    void ClearClutter()
    {
        InGameNotificationsTracker.Clear();
        Main.chatMonitor.Clear();
        for (int i = 0; i < Main.npc.Length; i++)
        {
            if (Main.npc[i].active)
            {
                Main.npc[i].active = false;
                Main.npc[i].life = 0;
            }
        }
        for (int i = 0; i < Main.projectile.Length; i++)
        {
            if (Main.projectile[i].active)
                Main.projectile[i].active = false;
        }
        for (int i = 0; i < Main.item.Length; i++)
        {
            if (Main.item[i].active)
                Main.item[i].active = false;
        }
        for (int i = 0; i < Main.popupText.Length; i++)
            Main.popupText[i].active = false;
        for (int i = 0; i < Main.dust.Length; i++)
            Main.dust[i].active = false;
    }

    NPC SpawnEnemy(Player player, float dx, int type, float dy = float.NaN)
    {
        float x = player.Center.X + dx;
        bool flying = !float.IsNaN(dy);
        float y = flying ? player.Center.Y + dy : FindGroundY((int)(x / 16f)) * 16f - 24f;
        int index = NPC.NewNPC(new EntitySource_WorldEvent(), (int)x, (int)y, type);
        if (index < 0 || index >= Main.maxNPCs)
            return null;
        NPC npc = Main.npc[index];
        npc.active = true;
        if (!flying)
        {
            npc.position.Y = FindGroundY((int)(x / 16f)) * 16f - npc.height;
            npc.velocity = Vector2.Zero;
        }
        return npc;
    }

    int ConvertCharm(Player player, int tier, bool showFailure = false)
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
            if (npc.active && npc.type == minionType)
                count++;
        return count;
    }

    int CountFlyingMinions()
    {
        int count = 0;
        foreach (NPC npc in Main.npc)
            if (npc.active && npc.type == minionType && npc.noTileCollide)
                count++;
        return count;
    }

    Projectile FindShot()
    {
        foreach (Projectile projectile in Main.projectile)
            if (projectile.active && projectile.type == shotType)
                return projectile;
        return null;
    }

    static ModConfig GetConfig()
    {
        Mod mod = ModLoader.GetMod("EnemyMinions");
        if (mod == null)
            return null;
        Type configType = mod.GetType().Assembly.GetType("EnemyMinions.Common.MinionConfig");
        if (configType == null)
            return null;
        PropertyInfo instance = configType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
        return instance?.GetValue(null) as ModConfig;
    }

    void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        Color[] data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using Texture2D texture = new(graphics, width, height);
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
