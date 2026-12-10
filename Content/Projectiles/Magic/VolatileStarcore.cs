using CalamityRebirth.Content.Items.Weapons.Magic;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Helium Flash starcore.
    /// The direct projectile remains alive for four seconds, applies Daybreak and Irradiated,
    /// and creates the fusion blast through its destruction handler.
    /// </summary>
    internal sealed class VolatileStarcore : ModProjectile
    {
        /// <summary>Source orange-red core dust type.</summary>
        private const int CoreDust = 262;
        /// <summary>Source yellow forward-trail dust type.</summary>
        private const int TrailDust = 264;
        /// <summary>Maximum lifetime measured in projectile updates.</summary>
        private const int Lifetime = 240;
        /// <summary>Number of frames in the vertical starcore animation sheet.</summary>
        private const int AnimationFrames = 6;
        /// <summary>Updates spent on each animation frame.</summary>
        private const int AnimationFrameTime = 2;
        /// <summary>Registers six animation frames.</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = AnimationFrames;
        }
        /// <summary>Configures a fast two-extra-update magic projectile with a 26-pixel hitbox.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = Lifetime;
            Projectile.alpha = 48;
        }
        /// <summary>
        /// Applies non-centered draw offsets, initializes rotation and sound,
        /// emits a two-part fire trail, rotates, and advances the six-frame animation.
        /// </summary>
        public override void AI()
        {
            DrawOffsetX = -10;
            DrawOriginOffsetY = -10;
            DrawOriginOffsetX = 0;
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(SoundID.NPCDeath56, Projectile.Center);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            }
            if (Projectile.localAI[0] >= 5f)
                SpawnDust();
            Lighting.AddLight(Projectile.Center, 1.8f, 1.6f, 0.5f);
            Projectile.rotation += 0.11f;
            Projectile.localAI[0] += 1f;
            Projectile.frameCounter++;
            if (Projectile.frameCounter > AnimationFrameTime)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= AnimationFrames)
                Projectile.frame = 0;
        }
        /// <summary>Spawns two core dusts and four forward-trailing dusts at the specified scales.</summary>
        private void SpawnDust()
        {
            for (int i = 0; i < 2; i++)
            {
                float scale = Main.rand.NextFloat(1f, 1.4f);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , CoreDust, 0f, 0f, 0, default, scale);
                Dust dust = Main.dust[dustIndex];
                dust.velocity *= 0.7f;
                dust.velocity += Projectile.velocity * 1.4f;
                dust.noGravity = true;
            }
            for (int i = 0; i < 4; i++)
            {
                float scale = Main.rand.NextFloat(1f, 1.4f);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , TrailDust, 0f, 0f, 0, default, scale);
                Dust dust = Main.dust[dustIndex];
                dust.velocity = Projectile.velocity * 0.8f;
                dust.noGravity = true;
            }
        }
        /// <summary>Applies three seconds of Daybreak and Irradiated to a struck NPC.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Daybreak, 180);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Irradiated", 180);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer", "Irradiated", 180);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "Irradiated", 180);
        }
        /// <summary>Applies the same three-second debuffs in PvP.</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Daybreak, 180);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Irradiated", 180);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer", "Irradiated", 180);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "Irradiated", 180);
        }
        /// <summary>
        /// Spawns a fusion blast with 12.5 percent of the starcore's current damage.
        /// The blast is created for every starcore death, including timeout.
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            int explosionDamage = (int)(HeliumFlash.ExplosionDamageMultiplier * Projectile.damage);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                , ModContent.ProjectileType<HeliumFlashBlast>(), explosionDamage, 9.5f, Projectile.owner);
        }
    }
}
