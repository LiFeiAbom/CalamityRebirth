using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 瘟疫喷吐器的绿色腐蚀火焰：无贴图、无限穿透，命中施加灾厄瘟疫减益。
    /// </summary>
    internal sealed class CorossiveFlames : ModProjectile
    {
        /// <summary>复用项目内透明贴图，火焰轮廓完全由绿色尘埃构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用十二像素判定、三次额外更新和九十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 90;
        }
        /// <summary>
        /// 前七个更新节拍只推进计数，之后约半数节拍生成粒子较大的绿色火焰尘。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0.25f, 0f);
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
                        , Projectile.position.Y), Projectile.width, Projectile.height
                        , DustID.GreenTorch, Projectile.velocity.X * 0.2f
                        , Projectile.velocity.Y * 0.2f, 100, default, 1f);
                    Dust dust = Main.dust[dustIndex];
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 2.5f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    if (Main.rand.NextBool(6))
                    {
                        dust.noGravity = true;
                        dust.scale *= 3f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    else
                    {
                        dust.scale *= 2f;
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
        /// <summary>命中后设置四帧玩家局部免疫，并施加三百帧瘟疫减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 4;
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 300);
        }
    }
}
