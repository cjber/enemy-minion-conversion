using System;
using System.IO;
using EnemyMinions.Common;
using EnemyMinions.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.NPCs;

/// <summary>
/// A charmed ordinary enemy that follows its owner and fights other enemies.
/// Its sprite is copied from the captured enemy type while it is alive.
/// </summary>
public class ConvertedMinion : ModNPC
{
    public int OwnerIndex = -1;
    public string OwnerName = "";
    public int SourceType = -1;
    public RosterEntry Entry;
    public int AttackCooldown;
    public bool Initialized;
    public int Xp;
    public int Identity { get; private set; }

    static int nextIdentity;
    int jumpCooldown;

    public Veterancy Rank => ConversionRules.RankForXp(Xp);

    public bool Flying => Entry.Flying;

    public RangedStyle Ranged => Entry.Ranged;

    public MinionRole Role => Entry.Role;

    public int SlotCost => Math.Max(1, Entry.SlotCost);

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 1;
    }

    public override void SetDefaults()
    {
        NPC.width = 24;
        NPC.height = 24;
        NPC.friendly = true;
        NPC.townNPC = false;
        NPC.aiStyle = -1;
        NPC.damage = 10;
        NPC.lifeMax = 30;
        NPC.life = 30;
        NPC.defense = 0;
        NPC.knockBackResist = 0.5f;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.value = 0f;
        NPC.npcSlots = 0f;
        NPC.noGravity = true;
    }

    public override bool CheckActive() => false;

    public override bool CanBeHitByNPC(NPC attacker) =>
        ModContent.GetInstance<MinionConfig>().MinionsTakeDamage;

    public override bool? CanBeHitByItem(Player player, Item item) => false;

    public override bool? CanBeHitByProjectile(Projectile projectile) =>
        ModContent.GetInstance<MinionConfig>().MinionsTakeDamage;

    static int NextIdentity()
    {
        nextIdentity++;
        if (nextIdentity <= 0)
            nextIdentity = 1;
        return nextIdentity;
    }

    public void Setup(int ownerIndex, string ownerName, int sourceType, MinionStats stats)
    {
        Vector2 center = NPC.Center;
        Identity = NextIdentity();
        OwnerIndex = ownerIndex;
        OwnerName = ownerName ?? "";
        SourceType = sourceType;
        Entry = ConversionRules.SanitizeEntry(stats.Entry);
        AttackCooldown = 0;
        jumpCooldown = 0;
        Xp = 0;
        NPC.width = stats.Width;
        NPC.height = stats.Height;
        NPC.Center = center;
        NPC.damage = stats.Damage;
        NPC.lifeMax = stats.MaxLife;
        NPC.life = stats.MaxLife;
        NPC.defense = stats.Defense;
        NPC.knockBackResist = stats.KnockBackResist;
        NPC.noGravity = true;
        NPC.noTileCollide = Flying;
        Initialized = true;
    }

    public void Restore(int ownerIndex, MinionRecord record)
    {
        MinionRecord clean = ConversionRules.SanitizeRecord(record);
        Identity = NextIdentity();
        OwnerIndex = ownerIndex;
        OwnerName = clean.OwnerName;
        SourceType = clean.SourceType;
        Entry = clean.Entry;
        AttackCooldown = 0;
        jumpCooldown = 0;
        Xp = clean.Xp;
        NPC.width = clean.Width;
        NPC.height = clean.Height;
        NPC.Center = new Vector2(clean.X, clean.Y);
        NPC.damage = clean.Damage;
        NPC.lifeMax = clean.LifeMax;
        NPC.life = clean.Life;
        NPC.defense = clean.Defense;
        NPC.knockBackResist = clean.KnockBackResist;
        NPC.noGravity = true;
        NPC.noTileCollide = Flying;
        Initialized = true;
    }

    public MinionRecord ToRecord()
    {
        return ConversionRules.SanitizeRecord(new MinionRecord(
            OwnerName,
            SourceType,
            Entry,
            NPC.Center.X,
            NPC.Center.Y,
            NPC.damage,
            NPC.life,
            NPC.lifeMax,
            NPC.defense,
            NPC.knockBackResist,
            NPC.width,
            NPC.height,
            Xp));
    }

    /// <summary>
    /// Credits damage this minion dealt. Crossing a rank threshold raises damage and health by the
    /// change in rank bonus, heals the gain and syncs the new rank to every client.
    /// </summary>
    public void AddXp(int damageDealt)
    {
        int gain = ConversionRules.XpGain(damageDealt);
        if (gain == 0 || !Initialized)
            return;
        Veterancy before = Rank;
        Xp = ConversionRules.NormalizeXp(Xp + gain);
        Veterancy after = Rank;
        if (after == before)
            return;
        NPC.damage = ConversionRules.PromoteStat(NPC.damage, before, after);
        int lifeMax = ConversionRules.PromoteStat(NPC.lifeMax, before, after);
        NPC.life += lifeMax - NPC.lifeMax;
        NPC.lifeMax = lifeMax;
        NPC.netUpdate = true;
        ConversionSystem.PlayPromotionEffect(NPC.Center, after);
        ConversionSystem.BroadcastPromotion(NPC.Center, after);
    }

    // The default hover box is the 16 px placeholder texture, not the enemy that is drawn.
    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox) => boundingBox = NPC.Hitbox;

    public override void ModifyTypeName(ref string typeName)
    {
        string source = SourceType > 0 && SourceType < NPCID.Count ? Lang.GetNPCNameValue(SourceType) : typeName;
        typeName = Rank == Veterancy.Recruit
            ? source
            : Language.GetTextValue($"Mods.EnemyMinions.Ranks.{Rank}", source);
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.Write(OwnerName ?? "");
        writer.Write((short)OwnerIndex);
        writer.Write((short)SourceType);
        writer.Write((byte)Entry.Rank);
        writer.Write((byte)Entry.Role);
        writer.Write((byte)Entry.Ranged);
        writer.Write(Entry.Flying);
        writer.Write((byte)Entry.SlotCost);
        writer.Write(AttackCooldown);
        writer.Write(Initialized);
        writer.Write(NPC.damage);
        writer.Write(NPC.lifeMax);
        writer.Write(NPC.defense);
        writer.Write(NPC.knockBackResist);
        writer.Write((short)NPC.width);
        writer.Write((short)NPC.height);
        writer.Write(Xp);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        Vector2 center = NPC.Center;
        OwnerName = reader.ReadString();
        OwnerIndex = reader.ReadInt16();
        SourceType = reader.ReadInt16();
        EnemyRank rank = (EnemyRank)reader.ReadByte();
        MinionRole role = (MinionRole)reader.ReadByte();
        RangedStyle ranged = (RangedStyle)reader.ReadByte();
        bool flying = reader.ReadBoolean();
        int slotCost = reader.ReadByte();
        Entry = ConversionRules.SanitizeEntry(new RosterEntry(rank, role, ranged, flying, slotCost));
        AttackCooldown = reader.ReadInt32();
        Initialized = reader.ReadBoolean();
        NPC.damage = reader.ReadInt32();
        NPC.lifeMax = reader.ReadInt32();
        NPC.defense = reader.ReadInt32();
        NPC.knockBackResist = reader.ReadSingle();
        int width = reader.ReadInt16();
        int height = reader.ReadInt16();
        Xp = ConversionRules.NormalizeXp(reader.ReadInt32());
        NPC.width = width;
        NPC.height = height;
        NPC.Center = center;
        NPC.noGravity = true;
        NPC.noTileCollide = Flying;
        if (NPC.life <= 0 || NPC.life > NPC.lifeMax)
            NPC.life = NPC.lifeMax;
    }

    public override void AI()
    {
        if (!Initialized)
            return;
        if (OwnerIndex < 0 || OwnerIndex >= Main.maxPlayers)
        {
            Despawn();
            return;
        }

        Player owner = Main.player[OwnerIndex];
        // A leaver's slot can be taken by someone else before this runs, so the name is compared too.
        bool left = owner == null || !owner.active
            || (!string.IsNullOrEmpty(OwnerName) && owner.name != OwnerName);
        if (left)
            ModContent.GetInstance<MinionSaveSystem>().Hold(this);
        if (left || owner.dead)
        {
            Despawn();
            return;
        }
        if (string.IsNullOrEmpty(OwnerName) && !string.IsNullOrEmpty(owner.name))
            OwnerName = owner.name;

        if (AttackCooldown > 0)
            AttackCooldown = ConversionRules.TickCooldown(AttackCooldown);
        if (jumpCooldown > 0)
            jumpCooldown--;

        Vector2? rally = ConversionSystem.RallyPoint(OwnerIndex);
        Vector2 anchor = rally ?? owner.Center;
        float groundY = rally?.Y ?? owner.Bottom.Y;
        NPC target = FindTarget(anchor, rally.HasValue);
        if (ConversionRules.ShouldTeleport(Vector2.Distance(NPC.Center, anchor)))
        {
            TeleportNear(anchor);
            return;
        }

        Vector2 goal;
        if (target != null && Role == MinionRole.Hopper)
        {
            goal = target.Center;
        }
        else if (target != null)
        {
            float side = ConversionRules.FlankDirection(NPC.whoAmI);
            if (Role == MinionRole.Shooter)
            {
                float standOff = ConversionRules.RangedStandOffDistance(target.width, NPC.width);
                if (Flying)
                {
                    float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 6f;
                    goal = new Vector2(target.Center.X + side * standOff, target.Center.Y - 24f + bob);
                }
                else
                {
                    goal = new Vector2(target.Center.X + side * standOff, groundY - NPC.height * 0.5f);
                }
            }
            else
            {
                float standOff = ConversionRules.StandOffDistance(target.width, NPC.width);
                if (Flying)
                {
                    float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 6f;
                    goal = new Vector2(target.Center.X + side * standOff, target.Center.Y - 6f + bob);
                }
                else
                {
                    goal = new Vector2(target.Center.X + side * standOff, groundY - NPC.height * 0.5f);
                }
            }
        }
        else
        {
            goal = rally.HasValue ? RallyHoldPoint(rally.Value) : FollowPoint(owner);
        }

        if (Flying)
            MoveFlying(goal);
        else if (Role == MinionRole.Hopper)
            MoveHopper(goal);
        else
            MoveGround(goal, target);

        if (Math.Abs(NPC.velocity.X) > 0.1f)
            NPC.direction = NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        else if (target != null)
            NPC.direction = NPC.spriteDirection = target.Center.X >= NPC.Center.X ? 1 : -1;

        NPC.frameCounter += 0.18;

        if (target != null && ConversionRules.ReadyToStrike(AttackCooldown))
        {
            if (Role == MinionRole.Shooter)
            {
                if (Collision.CanHitLine(NPC.position, NPC.width, NPC.height, target.position, target.width, target.height))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        FireShot(target);
                    AttackCooldown = ConversionRules.ShotFor(Ranged).CooldownTicks;
                }
            }
            else if (InReach(target))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int direction = target.Center.X >= NPC.Center.X ? 1 : -1;
                    int lifeBefore = target.life;
                    NPC.StrikeOtherNPC(target, NPC.damage, Role == MinionRole.Guard ? 6f : 2.5f, direction, false, false);
                    AddXp(lifeBefore - Math.Max(0, target.life));
                }
                AttackCooldown = ConversionRules.MeleeCooldownTicks(Role);
            }
        }
    }

    internal Projectile FireShot(NPC target)
    {
        Vector2 center = NPC.Center;
        ShotProfile profile = ConversionRules.ShotFor(Ranged);
        Vec2 aim = ConversionRules.AimWithDrop(
            new Vec2(center.X, center.Y),
            new Vec2(target.Center.X, target.Center.Y),
            profile.Speed,
            profile.Gravity);
        Vector2 velocity = new(aim.X, aim.Y);
        float offset = Math.Max(NPC.width, NPC.height) * 0.4f;
        Vector2 spawn = velocity.LengthSquared() > 0f
            ? center + Vector2.Normalize(velocity) * offset
            : center + Vector2.UnitX * offset;
        int shotIndex = Projectile.NewProjectile(
            new EntitySource_Parent(NPC),
            spawn,
            velocity,
            ModContent.ProjectileType<MinionShot>(),
            ConversionRules.ShotDamage(NPC.damage, Ranged, Entry.Rank, Rank),
            2.5f,
            Main.myPlayer,
            (float)Ranged);
        if (shotIndex < 0 || shotIndex >= Main.maxProjectiles || shotIndex >= Main.projectile.Length)
            return null;
        Projectile shot = Main.projectile[shotIndex];
        if (!shot.active || shot.ModProjectile is not MinionShot minionShot)
            return null;
        minionShot.SetSource(NPC.whoAmI, Identity, Main.player[OwnerIndex]);
        SoundEngine.PlaySound(SoundID.Item8, center);
        return shot;
    }

    NPC FindTarget(Vector2 anchor, bool rallied)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float aggroRange = rallied
            ? ConversionRules.RallyAttackRangePixels(Role, config.AggroRangeTiles)
            : ConversionRules.AttackRangePixels(Role, config.AggroRangeTiles);
        Vector2 reference = rallied || ConversionRules.MeasuresFromOwner(Role) ? anchor : NPC.Center;
        int count = Math.Min(Main.maxNPCs, Main.npc.Length);
        TargetSnapshot[] snapshots = new TargetSnapshot[count];
        for (int i = 0; i < count; i++)
        {
            NPC other = Main.npc[i];
            bool eligible = other.active
                && other.whoAmI != NPC.whoAmI
                && Vector2.Distance(other.Center, anchor) <= ConversionRules.GiveUpRangePixels;
            snapshots[i] = eligible
                ? ConversionSystem.Snapshot(other, reference)
                : new TargetSnapshot(false, false, false, false, false, false, false, 0f);
        }
        int index = ConversionRules.PickAttackTarget(snapshots, aggroRange, config.AttackBosses);
        return index >= 0 && index < count ? Main.npc[index] : null;
    }

    Vector2 FollowPoint(Player owner)
    {
        float side = ConversionRules.FlankDirection(NPC.whoAmI);
        if (Flying)
        {
            float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f + NPC.whoAmI) * 12f;
            return new Vector2(owner.Center.X + side * 72f, owner.Center.Y - 48f + bob);
        }
        if (Role == MinionRole.Guard)
            return new Vector2(owner.Center.X + owner.direction * ConversionRules.GuardFollowPixels, owner.Bottom.Y - NPC.height * 0.5f);
        return new Vector2(owner.Center.X + side * ConversionRules.FollowDistancePixels, owner.Bottom.Y - NPC.height * 0.5f);
    }

    Vector2 RallyHoldPoint(Vector2 banner)
    {
        float x = banner.X + ConversionRules.RallyOffset(NPC.whoAmI);
        if (Flying)
        {
            float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f + NPC.whoAmI) * 12f;
            return new Vector2(x, banner.Y - 72f + bob);
        }
        return new Vector2(x, banner.Y - NPC.height * 0.5f);
    }

    void MoveFlying(Vector2 goal)
    {
        Vec2 velocity = ConversionRules.Approach(
            new Vec2(NPC.velocity.X, NPC.velocity.Y),
            new Vec2(NPC.Center.X, NPC.Center.Y),
            new Vec2(goal.X, goal.Y),
            ConversionRules.FlyingMoveSpeed,
            ConversionRules.FlyingAcceleration);
        NPC.velocity = new Vector2(velocity.X, velocity.Y);
    }

    void MoveGround(Vector2 goal, NPC target)
    {
        bool wasOnGround = NPC.velocity.Y == 0f;
        Vec2 velocity = ConversionRules.Approach(
            new Vec2(NPC.velocity.X, 0f),
            new Vec2(NPC.Center.X, 0f),
            new Vec2(goal.X, 0f),
            ConversionRules.GroundMoveSpeed,
            ConversionRules.GroundAcceleration);
        NPC.velocity.X = velocity.X;

        NPC.velocity.Y = Math.Min(NPC.velocity.Y + ConversionRules.GravityPerTick, ConversionRules.MaxFallSpeed);

        bool targetAbove = target != null && target.Center.Y < NPC.Bottom.Y - 32f;
        bool ownerAbove = target == null && goal.Y < NPC.Center.Y - 32f;
        bool wantsToMove = Math.Abs(velocity.X) > 0.5f;
        bool blocked = wantsToMove && Math.Abs(NPC.velocity.X) < 0.4f && Math.Abs(NPC.velocity.Y) < 0.1f;
        if (wasOnGround && jumpCooldown == 0 && (targetAbove || ownerAbove || blocked))
        {
            NPC.velocity.Y = ConversionRules.JumpVelocity;
            jumpCooldown = 18;
        }
    }

    void MoveHopper(Vector2 goal)
    {
        bool onGround = NPC.velocity.Y == 0f;
        NPC.velocity.Y = Math.Min(NPC.velocity.Y + ConversionRules.GravityPerTick, ConversionRules.MaxFallSpeed);
        if (!onGround)
            return;
        NPC.velocity.X *= ConversionRules.HopGroundFriction;
        if (jumpCooldown > 0 || Math.Abs(goal.X - NPC.Center.X) < ConversionRules.HopSettleDistance)
            return;
        Vec2 hop = ConversionRules.HopToward(new Vec2(NPC.Center.X, NPC.Center.Y), new Vec2(goal.X, goal.Y));
        NPC.velocity = new Vector2(hop.X, hop.Y);
        jumpCooldown = ConversionRules.HopCooldownTicks;
    }

    bool InReach(NPC target)
    {
        Rectangle box = NPC.Hitbox;
        box.Inflate(14, 14);
        return box.Intersects(target.Hitbox);
    }

    void TeleportNear(Vector2 anchor)
    {
        float side = ConversionRules.FlankDirection(NPC.whoAmI);
        Vector2 destination = new Vector2(
            anchor.X + side * 40f,
            anchor.Y - (Flying ? 40f : 10f));
        Vector2 oldCenter = NPC.Center;
        NPC.Center = destination;
        NPC.velocity = Vector2.Zero;
        for (int i = 0; i < 10; i++)
        {
            float angle = i / 10f * MathHelper.TwoPi;
            Vector2 offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 14f;
            Dust dust = Dust.NewDustPerfect(oldCenter + offset, DustID.Torch, offset * 0.15f, 0, default, 1.1f);
            dust.noGravity = true;
            dust = Dust.NewDustPerfect(destination + offset, DustID.Torch, -offset * 0.15f, 0, default, 1.1f);
            dust.noGravity = true;
        }
    }

    void Despawn()
    {
        NPC.active = false;
        NPC.life = 0;
        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
    }

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!Initialized)
            return false;
        Texture2D marker = ModContent.Request<Texture2D>("EnemyMinions/Content/NPCs/ConvertedMinion").Value;
        bool hasSource = SourceType >= 0
            && SourceType < TextureAssets.Npc.Length
            && SourceType < Main.npcFrameCount.Length;
        if (hasSource)
        {
            Main.instance.LoadNPC(SourceType);
            if (TextureAssets.Npc[SourceType].IsLoaded)
            {
                Texture2D texture = TextureAssets.Npc[SourceType].Value;
                if (texture != null)
                {
                    int frameCount = Math.Max(1, Main.npcFrameCount[SourceType]);
                    int frameHeight = Math.Max(1, texture.Height / frameCount);
                    int frame = frameCount > 1 ? (int)NPC.frameCounter % frameCount : 0;
                    Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
                    Vector2 origin = new Vector2(texture.Width / 2f, frameHeight / 2f);
                    // Vanilla enemy sprites face left.
                    SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                    // Stand the frame on the hitbox bottom, as vanilla does, so walkers rest on the ground.
                    Vector2 position = new Vector2(NPC.Center.X, NPC.Bottom.Y - frameHeight * NPC.scale / 2f + 4f + NPC.gfxOffY);
                    spriteBatch.Draw(texture, position - screenPos, source, drawColor, 0f, origin, NPC.scale, effects, 0f);
                }
            }
        }
        DrawMarker(spriteBatch, screenPos, marker);
        DrawRankBadge(spriteBatch, screenPos);
        return false;
    }

    void DrawMarker(SpriteBatch spriteBatch, Vector2 screenPos, Texture2D marker)
    {
        float pulse = 1f + 0.12f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI);
        float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 2f;
        Vector2 markerPosition = new Vector2(NPC.Center.X, NPC.position.Y - 12f + bob) - screenPos;
        spriteBatch.Draw(marker, markerPosition, null, Color.White, 0f, new Vector2(marker.Width / 2f, marker.Height / 2f), pulse, SpriteEffects.None, 0f);
    }

    void DrawRankBadge(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        Veterancy rank = Rank;
        if (rank == Veterancy.Recruit)
            return;
        Texture2D sheet = ModContent.Request<Texture2D>("EnemyMinions/Content/NPCs/RankBadges").Value;
        int frameHeight = sheet.Height / 3;
        Rectangle frame = new(0, ((int)rank - 1) * frameHeight, sheet.Width, frameHeight);
        Vector2 position = new Vector2(NPC.Center.X, NPC.position.Y - 28f) - screenPos;
        spriteBatch.Draw(sheet, position, frame, Color.White, 0f, new Vector2(frame.Width / 2f, frame.Height / 2f), 1f, SpriteEffects.None, 0f);
    }
}
