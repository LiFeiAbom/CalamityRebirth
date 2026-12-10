using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Persistent 250-pixel fire field created by Venusian Bolt.
    /// It lasts two seconds, permits another local NPC hit after ten frames,
    /// and continuously sprays large orange fire dust from its center.
    /// </summary>
    internal sealed class VenusianExplosion : ModProjectile
    {
        /// <summary>Source fire dust type used by the persistent explosion.</summary>
        private const int FireDust = 55;
        /// <summary>Uses the project's transparent placeholder because damage is represented by dust.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>Configures a stationary non-tile-colliding magic field with local hit cooldown.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 250;
            Projectile.height = 250;
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        /// <summary>
        /// Advances a four-unit visual counter, plays the ignition sound once,
        /// and emits between seventeen and twenty-four expanding fire particles.
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.75f, 0.5f, 0.01f);
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            float dustCount = 25f;
            if (Projectile.ai[0] > 180f)
                dustCount -= (Projectile.ai[0] - 180f) / 2f;
            if (dustCount <= 0f)
            {
                Projectile.Kill();
                return;
            }
            dustCount *= 0.7f;
            Projectile.ai[0] += 4f;
            for (int i = 0; i < (int)dustCount; i++)
            {
                Vector2 direction = new(Main.rand.Next(-30, 31), Main.rand.Next(-30, 31));
                direction = direction.SafeNormalize(Vector2.UnitY) * Main.rand.Next(9, 27);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , FireDust, 0f, 0f, 100, default, 2.5f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                dust.velocity = direction;
            }
        }
        /// <summary>Applies five seconds of On Fire! each time an NPC is struck.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}
