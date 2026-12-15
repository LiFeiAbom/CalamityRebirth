using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 浩劫之息的红色硫火：无贴图、无限穿透，命中施加灾厄硫火减益。
    /// </summary>
    internal sealed class BrimstoneFireFriendly : ModProjectile
    {
        /// <summary>复用项目内透明贴图，火焰轮廓完全由红色尘埃构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用六像素判定、三次额外更新和九十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 90;
        }
        /// <summary>
        /// 前七个更新节拍只推进计数，之后约半数节拍生成红色硫火尘。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center
                , (255 - Projectile.alpha) * 0.25f / 255f
                , (255 - Projectile.alpha) * 0.05f / 255f
                , (255 - Projectile.alpha) * 0.05f / 255f);
            if (Projectile.timeLeft > 90)
                Projectile.timeLeft = 90;
            if (Projectile.ai[0] > 7f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 8f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 9f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 10f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                if (Main.rand.NextBool(2))
                {
                    int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                        , Projectile.position.Y), Projectile.width, Projectile.height, DustID.LifeDrain
                        , Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f
                        , 100, default, 1f);
                    Dust dust = Main.dust[dustIndex];
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 3f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    else
                    {
                        dust.scale *= 1.5f;
                    }
                    dust.velocity.X *= 1.2f;
                    dust.velocity.Y *= 1.2f;
                    dust.scale *= dustScale;
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>命中后设置七帧玩家局部免疫，并施加三百帧硫火减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 7;
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 300);
        }
    }
}
