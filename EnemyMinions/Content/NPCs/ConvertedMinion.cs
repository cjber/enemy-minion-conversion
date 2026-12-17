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
    public bool Flying;
    public RangedStyle Ranged;
    public int AttackCooldown;
    public bool Initialized;

    int jumpCooldown;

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

    public void Setup(int ownerIndex, string ownerName, int sourceType, MinionStats stats)
    {
        Vector2 center = NPC.Center;
        OwnerIndex = ownerIndex;
        OwnerName = ownerName ?? "";
        SourceType = sourceType;
        Flying = stats.Flying;
        Ranged = stats.Ranged;
        AttackCooldown = 0;
        jumpCooldown = 0;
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
        OwnerIndex = ownerIndex;
        OwnerName = clean.OwnerName;
        SourceType = clean.SourceType;
        Flying = clean.Flying;
        Ranged = clean.Ranged;
        AttackCooldown = 0;
        jumpCooldown = 0;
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
            Flying,
            Ranged,
            NPC.Center.X,
            NPC.Center.Y,
            NPC.damage,
            NPC.life,
            NPC.lifeMax,
            NPC.defense,
            NPC.knockBackResist,
            NPC.width,
            NPC.height));
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.Write(OwnerName ?? "");
        writer.Write((short)OwnerIndex);
        writer.Write((short)SourceType);
        writer.Write(Flying);
        writer.Write((byte)Ranged);
        writer.Write(AttackCooldown);
        writer.Write(Initialized);
        writer.Write(NPC.damage);
        writer.Write(NPC.lifeMax);
        writer.Write(NPC.defense);
        writer.Write(NPC.knockBackResist);
        writer.Write((short)NPC.width);
        writer.Write((short)NPC.height);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        Vector2 center = NPC.Center;
        OwnerName = reader.ReadString();
        OwnerIndex = reader.ReadInt16();
        SourceType = reader.ReadInt16();
        Flying = reader.ReadBoolean();
        Ranged = (RangedStyle)Math.Clamp((int)reader.ReadByte(), 0, (int)RangedStyle.Bone);
        AttackCooldown = reader.ReadInt32();
        Initialized = reader.ReadBoolean();
        NPC.damage = reader.ReadInt32();
        NPC.lifeMax = reader.ReadInt32();
        NPC.defense = reader.ReadInt32();
        NPC.knockBackResist = reader.ReadSingle();
        int width = reader.ReadInt16();
        int height = reader.ReadInt16();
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
        if (owner == null || !owner.active || owner.dead)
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

        NPC target = FindTarget(owner);
        float ownerDistance = Vector2.Distance(NPC.Center, owner.Center);
        if (ConversionRules.ShouldTeleport(ownerDistance))
        {
            TeleportNear(owner);
            return;
        }

        Vector2 goal;
        if (target != null)
        {
            float side = ConversionRules.FlankDirection(NPC.whoAmI);
            if (Ranged != RangedStyle.None)
            {
                float standOff = ConversionRules.RangedStandOffDistance(target.width, NPC.width);
                if (Flying)
                {
                    float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 6f;
                    goal = new Vector2(target.Center.X + side * standOff, target.Center.Y - 24f + bob);
                }
                else
                {
                    goal = new Vector2(target.Center.X + side * standOff, owner.Bottom.Y - NPC.height * 0.5f);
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
                    goal = new Vector2(target.Center.X + side * standOff, owner.Bottom.Y - NPC.height * 0.5f);
                }
            }
        }
        else
        {
            goal = FollowPoint(owner);
        }

        if (Flying)
            MoveFlying(goal);
        else
            MoveGround(goal, target);

        if (Math.Abs(NPC.velocity.X) > 0.1f)
            NPC.direction = NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        else if (target != null)
            NPC.direction = NPC.spriteDirection = target.Center.X >= NPC.Center.X ? 1 : -1;

        NPC.frameCounter += 0.18;

        if (target != null && ConversionRules.ReadyToStrike(AttackCooldown))
        {
            if (Ranged != RangedStyle.None)
            {
                if (Collision.CanHitLine(NPC.position, NPC.width, NPC.height, target.position, target.width, target.height))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        FireShot(target);
                    AttackCooldown = ConversionRules.AttackCooldownTicks;
                }
            }
            else if (InReach(target))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int direction = target.Center.X >= NPC.Center.X ? 1 : -1;
                    NPC.StrikeOtherNPC(target, NPC.damage, 2.5f, direction, false, false);
                }
                AttackCooldown = ConversionRules.AttackCooldownTicks;
            }
        }
    }

    void FireShot(NPC target)
    {
        Vector2 center = NPC.Center;
        Vec2 aim = ConversionRules.AimVelocity(
            new Vec2(center.X, center.Y),
            new Vec2(target.Center.X, target.Center.Y),
            ConversionRules.ProjectileSpeed);
        Vector2 velocity = new(aim.X, aim.Y);
        float offset = Math.Max(NPC.width, NPC.height) * 0.4f;
        Vector2 spawn = velocity.LengthSquared() > 0f
            ? center + Vector2.Normalize(velocity) * offset
            : center + Vector2.UnitX * offset;
        Projectile.NewProjectile(
            new EntitySource_Parent(NPC),
            spawn,
            velocity,
            ModContent.ProjectileType<MinionShot>(),
            NPC.damage,
            2.5f,
            OwnerIndex);
        SoundEngine.PlaySound(SoundID.Item8, center);
    }

    NPC FindTarget(Player owner)
    {
        MinionConfig config = ModContent.GetInstance<MinionConfig>();
        float aggroRange = ConversionRules.AggroRangePixels(config.AggroRangeTiles);
        int count = Math.Min(Main.maxNPCs, Main.npc.Length);
        TargetSnapshot[] snapshots = new TargetSnapshot[count];
        for (int i = 0; i < count; i++)
        {
            NPC other = Main.npc[i];
            bool eligible = other.active
                && other.whoAmI != NPC.whoAmI
                && Vector2.Distance(other.Center, owner.Center) <= ConversionRules.GiveUpRangePixels;
            snapshots[i] = eligible
                ? ConversionSystem.Snapshot(other, NPC.Center)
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
        return new Vector2(owner.Center.X + side * ConversionRules.FollowDistancePixels, owner.Bottom.Y - NPC.height * 0.5f);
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

    bool InReach(NPC target)
    {
        Rectangle box = NPC.Hitbox;
        box.Inflate(14, 14);
        return box.Intersects(target.Hitbox);
    }

    void TeleportNear(Player owner)
    {
        float side = ConversionRules.FlankDirection(NPC.whoAmI);
        Vector2 destination = new Vector2(
            owner.Center.X + side * 40f,
            owner.Center.Y - (Flying ? 40f : 10f));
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
                    SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                    spriteBatch.Draw(texture, NPC.Center - screenPos, source, drawColor, 0f, origin, NPC.scale, effects, 0f);
                }
            }
        }
        DrawMarker(spriteBatch, screenPos, marker);
        return false;
    }

    void DrawMarker(SpriteBatch spriteBatch, Vector2 screenPos, Texture2D marker)
    {
        float pulse = 1f + 0.12f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI);
        float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 2f;
        Vector2 markerPosition = new Vector2(NPC.Center.X, NPC.position.Y - 12f + bob) - screenPos;
        spriteBatch.Draw(marker, markerPosition, null, Color.White, 0f, new Vector2(marker.Width / 2f, marker.Height / 2f), pulse, SpriteEffects.None, 0f);
    }
}
