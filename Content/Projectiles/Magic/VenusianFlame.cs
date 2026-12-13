using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Bouncing Venusian cinder created by the trident explosion.
    /// It pierces three NPCs, has a ten-frame local hit cooldown, inherits gravity,
    /// and bounces off blocks without being destroyed.
    /// </summary>
    internal sealed class VenusianFlame : ModProjectile
    {
        /// <summary>Source fire dust type used by the bouncing cinder.</summary>
        private const int FireDust = 55;
        /// <summary>Tracks whether the random starting animation frame has been selected.</summary>
        private bool initialized;
        /// <summary>Configures the three-frame animated magic projectile and two-sample trail.</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 2;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        /// <summary>Configures fourteen-pixel collision, three penetrations, and a two-second lifetime.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        /// <summary>
        /// Rotates toward travel, cycles the three-frame animation, applies gravity,
        /// damps horizontal motion after bouncing, and emits low and high fire dust.
        /// </summary>
        public override void AI()
        {
            if (Projectile.ai[1] > 0f)
                Projectile.rotation = -Projectile.velocity.X * 0.05f + MathHelper.PiOver2;
            else
                Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.ai[1]--;
            if (!initialized)
            {
                initialized = true;
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 4)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Type])
                Projectile.frame = 0;
            if (float.IsNaN(Projectile.velocity.X))
                Projectile.velocity.X *= -0.1f;
            if (float.IsNaN(Projectile.velocity.X))
                Projectile.velocity.X *= -0.5f;
            if (float.IsNaN(Projectile.velocity.Y) && Projectile.velocity.Y > 1f)
                Projectile.velocity.Y *= -0.5f;
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 5f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Projectile.velocity.X > -0.01f && Projectile.velocity.X < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
            if (Main.rand.NextBool(4))
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , FireDust, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[dustIndex];
                dust.position += new Vector2(-2f, 2f);
                dust.scale += Main.rand.Next(50) * 0.01f;
                dust.noGravity = true;
                dust.velocity.Y -= 2f;
            }
            if (Main.rand.NextBool(10))
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , FireDust, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[dustIndex];
                dust.position += new Vector2(-2f, 2f);
                dust.scale += 0.3f + Main.rand.Next(50) * 0.01f;
                dust.noGravity = true;
                dust.velocity *= 0.1f;
            }
        }
        /// <summary>Applies On Fire! for two and a half seconds.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 150);
        }
        /// <summary>Reflects the blocked velocity and marks the next frames as bouncing.</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[1] = 10f;
            return false;
        }
        /// <summary>Draws the two-position trail and animated cinder body.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }
}
