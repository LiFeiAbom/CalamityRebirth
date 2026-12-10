using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Orb fired by Forbidden Sun.
    /// It uses the original four-frame chaos flame texture, expires in water,
    /// and always spawns a long-lived repeated-hit Sunburst on destruction.
    /// </summary>
    internal sealed class ForbiddenSunProjectile : ModProjectile
    {
        /// <summary>First fire dust type used by the forbidden orb.</summary>
        private const int FireDust = 16;
        /// <summary>Second fire dust type used by the forbidden orb.</summary>
        private const int AlternateFireDust = 174;
        /// <summary>Uses the copied four-frame chaos flame texture.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/Magic/ChaosFlameSmall";
        /// <summary>Registers the four animation frames.</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        /// <summary>Configures a single-penetration ten-second magic orb.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Magic;
        }
        /// <summary>
        /// Rotates toward velocity, advances one frame every four updates,
        /// extinguishes in non-lava liquids, and emits occasional fire dust.
        /// </summary>
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.frameCounter++ % 4 == 0)
                Projectile.frame++;
            if (Projectile.frame >= Main.projFrames[Type])
                Projectile.frame = 0;
            float lightFactor = (255 - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, 0.25f * lightFactor, 0.2f * lightFactor, 0.01f * lightFactor);
            if (Projectile.wet && !Projectile.lavaWet)
                Projectile.Kill();
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            if (Main.rand.NextBool(4))
            {
                int dustType = Main.rand.NextBool(3) ? FireDust : AlternateFireDust;
                int dustIndex = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, dustType, 0f, 0f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 0f;
            }
        }
        /// <summary>Spawns a same-damage Sunburst at the orb's world position.</summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                    , ModContent.ProjectileType<ForbiddenSunburst>(), Projectile.damage
                    , Projectile.knockBack, Projectile.owner);
        }
        /// <summary>Applies five seconds of On Fire! to a directly struck NPC.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}
