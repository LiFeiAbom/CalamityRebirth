using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// Lashes of Chaos fireball.
    /// It animates through six brimstone frames, penetrates two targets with local cooldown,
    /// and creates a static repeated-hit explosion whenever it disappears.
    /// </summary>
    internal sealed class BrimstoneHellfireballFriendly : ModProjectile
    {
        /// <summary>Vanilla dust type used for the brimstone trail.</summary>
        private const int BrimstoneDust = 235;
        /// <summary>Uses the copied six-frame Brimstone Hellfireball texture.</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/Magic/BrimstoneHellfireball";
        /// <summary>Registers six animation frames and a three-sample afterimage trail.</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        /// <summary>Configures a two-penetration ten-frame local hit cooldown magic fireball.</summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.penetrate = 2;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        /// <summary>
        /// Animates one frame every ten updates, fades in, aligns sprite direction,
        /// emits brimstone dust, and plays the vanilla fireball sound once.
        /// </summary>
        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 9)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= 6)
                Projectile.frame = 0;
            if (Projectile.alpha > 5)
                Projectile.alpha -= 15;
            if (Projectile.alpha < 5)
                Projectile.alpha = 5;
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0f ? 1 : -1;
            Projectile.rotation = Projectile.velocity.ToRotation()
                + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                - MathHelper.ToRadians(90f) * Projectile.direction;
            int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                , BrimstoneDust, 0f, 0f, 170, default, 1.1f);
            Dust dust = Main.dust[dustIndex];
            dust.noGravity = true;
            dust.velocity *= 0.5f;
            dust.velocity += Projectile.velocity * 0.1f;
            float lightFactor = (255 - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, 0.5f * lightFactor, 0.05f * lightFactor, 0.05f * lightFactor);
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
        }
        /// <summary>Spawns a same-damage fire explosion at the current center.</summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                    , ModContent.ProjectileType<HellfireExplosionFriendly>(), Projectile.damage
                    , Projectile.knockBack, Projectile.owner);
        }
        /// <summary>Applies four seconds of the loaded Calamity branch's Brimstone Flames.</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "BrimstoneFlames", 240);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer", "BrimstoneFlames", 240);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "BrimstoneFlames", 240);
        }
        /// <summary>Draws the three-frame trail and current fireball.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }
}
