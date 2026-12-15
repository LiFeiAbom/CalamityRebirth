using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 净化烈焰的紫色宇宙火焰：无贴图、无限穿透，命中施加弑神者狱火。
    /// </summary>
    internal sealed class EssenceFire : ModProjectile
    {
        /// <summary>复用项目内透明贴图，火焰视觉完全由紫色宇宙尘构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用六像素判定、三次额外更新和五十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 50;
        }
        /// <summary>
        /// 弹体持续放大至最多约一点五倍；前五个更新节拍只推进计数，之后生成紫色火焰尘。
        /// </summary>
        public override void AI()
        {
            if (Projectile.scale <= 1.5f)
                Projectile.scale *= 1.01f;
            Lighting.AddLight(Projectile.Center
                , (255 - Projectile.alpha) * 0.35f / 255f
                , 0f
                , (255 - Projectile.alpha) * 0.45f / 255f);
            if (Projectile.timeLeft > 50)
                Projectile.timeLeft = 50;
            if (Projectile.ai[0] > 5f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 6f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 7f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 8f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                if (Main.rand.NextBool(2))
                {
                    int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                        , Projectile.position.Y), Projectile.width, Projectile.height
                        , DustID.ShadowbeamStaff
                        , Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f
                        , 100, default, 1f);
                    Dust dust = Main.dust[dustIndex];
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 1.75f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    else
                    {
                        dust.scale *= 0.5f;
                    }
                    dust.velocity.X *= 1.2f;
                    dust.velocity.Y *= 1.2f;
                    dust.scale *= dustScale;
                    dust.velocity += Projectile.velocity;
                    if (!dust.noGravity)
                        dust.velocity *= 0.5f;
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>命中施加三百帧弑神者狱火，并将命中免疫设置为单帧。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "GodSlayerInferno", 300);
            target.immune[Projectile.owner] = 1;
        }
    }
}
