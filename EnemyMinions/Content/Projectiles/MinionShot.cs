using System;
using EnemyMinions.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Projectiles;

/// <summary>
/// The charm bolt fired by converted ranged enemies. ai[0] holds the minion's RangedStyle, and
/// the server-side source fields hold the firing minion and its identity so a hit earns it
/// experience. The style sets the bolt's tint, arc, pierce, homing and debuff. The server owns
/// the bolt in multiplayer, and it hits hostile NPCs through the normal friendly projectile rules.
/// </summary>
public class MinionShot : ModProjectile
{
    const float HomingRangePixels = 400f;
    const float HomingTurn = 0.08f;
    const float MaxFallSpeed = 14f;

    public int SourceMinionIndex { get; private set; } = -1;
    public int SourceMinionId { get; private set; }

    Player sourcePlayer;

    RangedStyle Style => (RangedStyle)Math.Clamp((int)Projectile.ai[0], 0, (int)RangedStyle.Ichor);

    public void SetSource(int minionIndex, int minionId, Player player)
    {
        SourceMinionIndex = minionIndex;
        SourceMinionId = minionId;
        sourcePlayer = player;
    }

    public override void SetDefaults()
    {
        sourcePlayer = null;
        SourceMinionIndex = -1;
        SourceMinionId = 0;
        Projectile.width = 10;
        Projectile.height = 10;
        Projectile.aiStyle = 0;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.npcProj = true;
        Projectile.DamageType = DamageClass.Summon;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 120;
        Projectile.tileCollide = true;
        Projectile.ignoreWater = true;
        Projectile.light = 0.3f;
        Projectile.extraUpdates = 1;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 10;
    }

    public override void AI()
    {
        ShotProfile profile = ConversionRules.ShotFor(Style);
        if (Projectile.localAI[0] == 0f)
        {
            Projectile.localAI[0] = 1f;
            Projectile.penetrate = profile.Pierce;
        }
        if (profile.Gravity > 0f)
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + profile.Gravity, MaxFallSpeed);
        if (profile.Homing)
            SteerTowardNearestEnemy(profile.Speed);
        Projectile.rotation = Projectile.velocity.ToRotation();
        Lighting.AddLight(Projectile.Center, TintFor(Style).ToVector3() * 0.35f);
    }

    void SteerTowardNearestEnemy(float speed)
    {
        NPC best = null;
        float bestDistance = HomingRangePixels;
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.friendly || npc.dontTakeDamage || !npc.CanBeChasedBy())
                continue;
            float distance = Vector2.Distance(npc.Center, Projectile.Center);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = npc;
            }
        }
        if (best == null)
            return;
        Vector2 desired = Vector2.Normalize(best.Center - Projectile.Center) * speed;
        Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, HomingTurn);
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        // A shot can outlive its minion. Credit the original player before a lethal strike,
        // but never a different player who joined in the same slot.
        if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.owner == Main.myPlayer && Projectile.npcProj
            && sourcePlayer is { active: true } && sourcePlayer.whoAmI >= 0 && sourcePlayer.whoAmI < Main.maxPlayers
            && Main.player[sourcePlayer.whoAmI] == sourcePlayer)
            target.ApplyInteraction(sourcePlayer.whoAmI);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        ShotProfile profile = ConversionRules.ShotFor(Style);
        int buff = BuffFor(profile.Debuff);
        if (buff > 0 && profile.DebuffTicks > 0)
            target.AddBuff(buff, profile.DebuffTicks);
        ConversionSystem.CreditShotHit(Projectile, damageDone);
    }

    public override Color? GetAlpha(Color lightColor) => TintFor(Style);

    public override void OnKill(int timeLeft)
    {
        Color tint = TintFor(Style);
        for (int i = 0; i < 4; i++)
        {
            Vector2 velocity = Main.rand.NextVector2Circular(1.2f, 1.2f);
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.TintableDustLighted, velocity, 0, tint, 0.9f);
            dust.noGravity = true;
        }
    }

    static int BuffFor(ShotDebuff debuff) => debuff switch
    {
        ShotDebuff.OnFire => BuffID.OnFire,
        ShotDebuff.Poisoned => BuffID.Poisoned,
        ShotDebuff.Frostburn => BuffID.Frostburn,
        ShotDebuff.CursedInferno => BuffID.CursedInferno,
        ShotDebuff.Ichor => BuffID.Ichor,
        _ => 0,
    };

    /// <summary>
    /// The colour the gold bolt sprite is drawn in for each style, so players can tell
    /// a poison sting from a frost shot at a glance.
    /// </summary>
    static Color TintFor(RangedStyle style) => style switch
    {
        RangedStyle.Arrow => new Color(235, 215, 160),
        RangedStyle.Gun => new Color(255, 245, 200),
        RangedStyle.Magic => new Color(200, 140, 255),
        RangedStyle.Fire => new Color(255, 140, 60),
        RangedStyle.Sting => new Color(150, 230, 90),
        RangedStyle.Bone => new Color(240, 235, 220),
        RangedStyle.Frost => new Color(140, 220, 255),
        RangedStyle.Cursed => new Color(170, 255, 80),
        RangedStyle.Ichor => new Color(255, 220, 60),
        _ => Color.White,
    };
}
