using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Helium Flash fusion blast.
    /// It uses a 210-pixel circular hitbox, lasts forty frames, permits one local NPC hit
    /// every eight frames, and applies Daybreak to everything caught in the field.
    /// </summary>
    internal sealed class HeliumFlashBlast : ModProjectile
    {
        /// <summary>Source orange-red explosion dust type.</summary>
        private const int PrimaryDust = 262;
        /// <summary>Source red explosion dust type.</summary>
        private const int SecondaryDust = 87;
        /// <summary>Explosion duration in projectile updates.</summary>
        private const int Lifetime = 40;
        /// <summary>Circular hit radius around the explosion center.</summary>
        private const float ExplosionRadius = 210f;
        /// <summary>Initial radial dust count emitted each update.</summary>
        private const float StartDustQuantity = 36f;
        /// <summary>Uses the project's transparent placeholder.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>Configures a stationary magic field with local hit cooldown.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 250;
            Projectile.height = 250;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }
        /// <summary>Plays both ignition sounds once and advances the radial dust field.</summary>
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item88, Projectile.Center);
                Projectile.localAI[1] = StartDustQuantity;
            }
            DrawExplosion();
            Projectile.localAI[0] += 1f;
        }
        /// <summary>
        /// Spawns orange and red firework dust in all directions.
        /// The final fifteen updates taper the particle count by one per frame.
        /// </summary>
        private void DrawExplosion()
        {
            if (Projectile.localAI[0] >= Lifetime - 15)
                Projectile.localAI[1] -= 1f;
            int dustCount = (int)Projectile.localAI[1];
            for (int i = 0; i < dustCount; i++)
            {
                int dustType = Main.rand.NextBool(3) ? PrimaryDust : SecondaryDust;
                float scale = Main.rand.NextFloat(2f, 2.5f);
                Vector2 direction = new(Main.rand.NextFloat(-30f, 30f), Main.rand.NextFloat(-30f, 30f));
                Vector2 velocity = direction.SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(5f, 24f);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , dustType, 0f, 0f, 0, default, scale);
                Dust dust = Main.dust[dustIndex];
                dust.position = Projectile.Center + Main.rand.NextVector2Circular(10f, 10f);
                dust.velocity = velocity;
                dust.noGravity = true;
            }
        }
        /// <summary>Applies five seconds of Daybreak each time an NPC enters the hit field.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Daybreak, 300);
        }
        /// <summary>Uses the shared circular-versus-rectangle collision helper.</summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return ProjUtil.CircularHitboxCollision(Projectile.Center, ExplosionRadius, targetHitbox);
        }
    }
}
