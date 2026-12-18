using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EnemyMinions.Content.Projectiles;

/// <summary>
/// The planted rally banner. It stands where it was placed, ripples its cloth and lasts until its owner
/// plants another, recalls it or leaves the world. Minions read its position as their hold point.
/// </summary>
public class RallyBanner : ModProjectile
{
    public const int BannerHeight = 56;
    const int LifetimeTicks = 60 * 60 * 30;

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = 2;
    }

    public override void SetDefaults()
    {
        Projectile.width = 24;
        Projectile.height = BannerHeight;
        Projectile.friendly = false;
        Projectile.hostile = false;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = LifetimeTicks;
        Projectile.netImportant = true;
    }

    public override void AI()
    {
        Player owner = Main.player[Projectile.owner];
        if (owner == null || !owner.active || owner.dead)
        {
            Projectile.Kill();
            return;
        }
        Projectile.timeLeft = LifetimeTicks;
        Projectile.velocity = Vector2.Zero;
        if (++Projectile.frameCounter >= 14)
        {
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % 2;
        }
        Lighting.AddLight(Projectile.Top, 0.35f, 0.12f, 0.12f);
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 10; i++)
        {
            Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 20f), DustID.Smoke, Main.rand.NextVector2Circular(1f, 1f), 0, default, 1f);
            dust.noGravity = true;
        }
    }
}
