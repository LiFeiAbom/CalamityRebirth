using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Repeated-hit brimstone explosion created by the Lashes of Chaos projectile.
    /// Its 130-pixel rectangle persists for three seconds and can strike the same NPC every ten frames.
    /// </summary>
    internal sealed class HellfireExplosionFriendly : ModProjectile
    {
        /// <summary>Vanilla dust type used for the brimstone field.</summary>
        private const int BrimstoneDust = 235;
        /// <summary>Uses the project's transparent placeholder.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>Configures a stationary three-second magic field with local hit cooldown.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 130;
            Projectile.height = 130;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        /// <summary>
        /// Emits brimstone dust in all directions and advances the visual counter by four each frame.
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.9f, 0f, 0f);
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
                Vector2 direction = new(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                direction = direction.SafeNormalize(Vector2.UnitY) * Main.rand.Next(3, 9);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , BrimstoneDust, 0f, 0f, 100, default, 1.5f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                dust.velocity = direction;
            }
        }
        /// <summary>Applies four seconds of the loaded Calamity branch's Brimstone Flames.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "BrimstoneFlames", 240);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer", "BrimstoneFlames", 240);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "BrimstoneFlames", 240);
        }
    }
}
