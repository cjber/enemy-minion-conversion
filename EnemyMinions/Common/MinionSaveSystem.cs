using System.Collections.Generic;
using EnemyMinions.Content.NPCs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EnemyMinions.Common;

/// <summary>
/// Saves the owner, captured enemy, roster entry and scaled stats of converted minions with the world and
/// spawns them again after a reload, or when an owner who left a server rejoins.
/// </summary>
public class MinionSaveSystem : ModSystem
{
    const string MinionsKey = "minions";

    readonly Dictionary<string, List<MinionRecord>> pending = new();

    public override void ClearWorld()
    {
        pending.Clear();
    }

    public override void OnWorldLoad()
    {
        pending.Clear();
        if (Main.netMode != NetmodeID.MultiplayerClient)
            ClearActiveMinions();
    }

    public override void OnWorldUnload()
    {
        pending.Clear();
    }

    public override void PostUpdateEverything()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || pending.Count == 0)
            return;
        for (int i = 0; i < Main.maxPlayers; i++)
        {
            Player player = Main.player[i];
            if (player == null || !player.active || player.dead || string.IsNullOrEmpty(player.name))
                continue;
            RestorePending(player);
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        if (!config.KeepMinionsOnSave)
            return;
        List<MinionRecord> records = CaptureRecords();
        // Autosaves run off the game thread, which can queue or restore a held minion meanwhile.
        lock (pending)
        {
            foreach (List<MinionRecord> waiting in pending.Values)
                records.AddRange(waiting);
        }
        if (records.Count == 0)
            return;
        List<TagCompound> list = new();
        foreach (MinionRecord record in records)
            list.Add(ToTag(record));
        tag[MinionsKey] = list;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        pending.Clear();
        if (!tag.ContainsKey(MinionsKey))
            return;
        foreach (TagCompound entry in tag.GetList<TagCompound>(MinionsKey))
        {
            if (TryFromTag(entry, out MinionRecord record))
                Queue(record);
        }
    }

    public static List<MinionRecord> CaptureRecords()
    {
        List<MinionRecord> records = new();
        if (Main.npc == null)
            return records;
        int minionType = ModContent.NPCType<ConvertedMinion>();
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != minionType)
                continue;
            if (npc.ModNPC is ConvertedMinion minion && minion.Initialized)
                records.Add(minion.ToRecord());
        }
        return records;
    }

    /// <summary>Keeps a minion whose owner left until they rejoin.</summary>
    public void Hold(ConvertedMinion minion)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient)
            Queue(minion.ToRecord());
    }

    void Queue(MinionRecord record)
    {
        if (string.IsNullOrEmpty(record.OwnerName))
            return;
        lock (pending)
        {
            if (!pending.TryGetValue(record.OwnerName, out List<MinionRecord> list))
            {
                list = new List<MinionRecord>();
                pending[record.OwnerName] = list;
            }
            list.Add(record);
        }
    }

    public void ClearPending(string ownerName)
    {
        if (string.IsNullOrEmpty(ownerName))
            return;
        lock (pending)
            pending.Remove(ownerName);
    }

    public int RestorePending(Player player)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return 0;
        if (player == null || !player.active || player.dead || string.IsNullOrEmpty(player.name))
            return 0;
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        if (!config.KeepMinionsOnSave)
        {
            pending.Clear();
            return 0;
        }
        List<MinionRecord> list;
        lock (pending)
        {
            if (!pending.Remove(player.name, out list))
                return 0;
        }
        int spawned = 0;
        foreach (MinionRecord record in list)
        {
            if (SpawnRestored(player, record) != null)
                spawned++;
        }
        return spawned;
    }

    public ConvertedMinion SpawnRestored(Player player, MinionRecord record)
    {
        MinionRecord clean = ConversionRules.SanitizeRecord(record);
        if (clean.SourceType <= 0)
            return null;
        int minionIndex = NPC.NewNPC(
            new EntitySource_SpawnNPC(),
            (int)clean.X,
            (int)clean.Y,
            ModContent.NPCType<ConvertedMinion>());
        if (minionIndex < 0 || minionIndex >= Main.maxNPCs)
            return null;
        NPC npc = Main.npc[minionIndex];
        if (npc.ModNPC is not ConvertedMinion minion)
            return null;
        minion.Restore(player.whoAmI, clean);
        npc.netUpdate = true;
        return minion;
    }

    static void ClearActiveMinions()
    {
        if (Main.npc == null)
            return;
        int minionType = ModContent.NPCType<ConvertedMinion>();
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && npc.type == minionType)
            {
                npc.active = false;
                npc.life = 0;
            }
        }
    }

    static TagCompound ToTag(MinionRecord record)
    {
        TagCompound tag = new();
        tag["owner"] = record.OwnerName;
        tag["source"] = record.SourceType;
        tag["rank"] = (int)record.Entry.Rank;
        tag["role"] = (int)record.Entry.Role;
        tag["ranged"] = (int)record.Entry.Ranged;
        tag["flying"] = record.Entry.Flying;
        tag["slots"] = record.Entry.SlotCost;
        tag["x"] = record.X;
        tag["y"] = record.Y;
        tag["damage"] = record.Damage;
        tag["life"] = record.Life;
        tag["lifeMax"] = record.LifeMax;
        tag["defense"] = record.Defense;
        tag["knockBackResist"] = record.KnockBackResist;
        tag["width"] = record.Width;
        tag["height"] = record.Height;
        tag["xp"] = record.Xp;
        return tag;
    }

    static bool TryFromTag(TagCompound tag, out MinionRecord record)
    {
        record = default;
        if (!tag.ContainsKey("owner") || !tag.ContainsKey("source"))
            return false;
        string owner = tag.GetString("owner");
        int sourceType = tag.GetInt("source");
        if (string.IsNullOrWhiteSpace(owner) || sourceType <= 0)
            return false;
        record = ConversionRules.SanitizeRecord(new MinionRecord(
            owner,
            sourceType,
            new RosterEntry(
                (EnemyRank)tag.GetInt("rank"),
                (MinionRole)tag.GetInt("role"),
                (RangedStyle)tag.GetInt("ranged"),
                tag.GetBool("flying"),
                tag.GetInt("slots")),
            tag.GetFloat("x"),
            tag.GetFloat("y"),
            tag.GetInt("damage"),
            tag.GetInt("life"),
            tag.GetInt("lifeMax"),
            tag.GetInt("defense"),
            tag.GetFloat("knockBackResist"),
            tag.GetInt("width"),
            tag.GetInt("height"),
            tag.GetInt("xp")));
        return true;
    }
}
