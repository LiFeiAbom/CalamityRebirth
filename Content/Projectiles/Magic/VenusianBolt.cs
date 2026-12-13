using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Direct trident projectile fired by Venusian Trident.
    /// Its 20-pixel body leaves a short afterimage trail, burns on contact,
    /// and splits on destruction into a fire field and several bouncing cinders.
    /// </summary>
    internal sealed class VenusianBolt : ModProjectile
    {
        /// <summary>Source fire dust type used by the trident bolt and its descendants.</summary>
        private const int FireDust = 55;
        /// <summary>Enables the four-sample projectile trail.</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        /// <summary>Configures a single-penetration magic bolt with one extra update.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Magic;
        }
        /// <summary>
        /// Aligns the sprite to its velocity, extinguishes in non-lava liquids,
        /// and emits three orange trail dusts every update.
        /// </summary>
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(45f);
            Lighting.AddLight(Projectile.Center, 0.25f, 0.2f, 0f);
            if (Projectile.wet && !Projectile.lavaWet)
                Projectile.Kill();
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item73, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            for (int i = 0; i < 3; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , FireDust, 0f, 0f, 100, default, 1.2f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                dust.velocity += Projectile.velocity * 0.1f;
            }
        }
        /// <summary>Applies five seconds of On Fire! to the first NPC struck.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
        /// <summary>
        /// Spawns the full-damage fire field and seven to nine cinders at the old bolt position.
        /// Cinders inherit 75 percent damage and a random outward velocity.
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                , ModContent.ProjectileType<VenusianExplosion>(), Projectile.damage, 6f, Projectile.owner);
            int cinderDamage = (int)(Projectile.damage * 0.75f);
            Vector2 cinderPosition = Projectile.oldPosition + Projectile.Size * 0.5f;
            int cinderCount = Main.rand.Next(7, 10);
            for (int i = 0; i < cinderCount; i++)
            {
                Vector2 direction = new(Main.rand.Next(-100, 101), Main.rand.Next(-100, 101));
                while (direction.X == 0f && direction.Y == 0f)
                    direction = new Vector2(Main.rand.Next(-100, 101), Main.rand.Next(-100, 101));
                direction.Normalize();
                Vector2 velocity = direction * Main.rand.Next(70, 101) * 0.1f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), cinderPosition, velocity
                    , ModContent.ProjectileType<VenusianFlame>(), cinderDamage, 0f, Projectile.owner);
            }
        }
        /// <summary>Draws the cached trail and current projectile through the shared projectile helper.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }
}
