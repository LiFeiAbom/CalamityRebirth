using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Long-lived 220-pixel fire explosion created by Forbidden Sun.
    /// It damages repeatedly through the normal rectangle hitbox and resets each struck
    /// target's owner immunity to eight frames before applying On Fire!.
    /// </summary>
    internal sealed class ForbiddenSunburst : ModProjectile
    {
        /// <summary>Source fire dust type used by the Sunburst field.</summary>
        private const int FireDust = 55;
        /// <summary>Uses the project's transparent placeholder because the field is drawn with dust.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>Configures a stationary fifteen-second magic explosion field.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 220;
            Projectile.height = 220;
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.DamageType = DamageClass.Magic;
        }
        /// <summary>
        /// Emits between seventeen and twenty-four fire particles each frame.
        /// The visual counter advances by four to preserve the original density and shape.
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.75f, 0.5f, 0f);
            if (Projectile.wet && !Projectile.lavaWet)
                Projectile.Kill();
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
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
                Vector2 direction = new(Main.rand.Next(-25, 26), Main.rand.Next(-25, 26));
                direction = direction.SafeNormalize(Vector2.UnitY) * Main.rand.Next(9, 24);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , FireDust, 0f, 0f, 100, default, 2.5f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                dust.velocity = direction;
            }
        }
        /// <summary>Forces an eight-frame owner immunity window and applies five seconds of On Fire!.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 8;
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}
