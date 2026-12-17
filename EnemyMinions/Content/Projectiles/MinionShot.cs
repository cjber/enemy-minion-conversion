using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Projectiles;

/// <summary>
/// The golden bolt fired by converted ranged enemies. Its owner is the minion's owner player,
/// so it hits hostile NPCs through the normal friendly projectile rules.
/// </summary>
public class MinionShot : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 10;
        Projectile.height = 10;
        Projectile.aiStyle = 0;
        Projectile.friendly = true;
        Projectile.hostile = false;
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
        Projectile.rotation = Projectile.velocity.ToRotation();
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 4; i++)
        {
            Vector2 velocity = Main.rand.NextVector2Circular(1.2f, 1.2f);
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, velocity, 0, default, 0.9f);
            dust.noGravity = true;
        }
    }
}
