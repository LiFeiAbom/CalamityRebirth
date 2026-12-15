using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 泰拉焰爆器的绿色火焰：无贴图、无限穿透，并由绿色火焰尘构成可见轨迹。
    /// </summary>
    internal sealed class TerraFireGreen : ModProjectile
    {
        /// <summary>复用项目内透明贴图，避免投射物本体覆盖纯尘焰视觉。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>
        /// 使用十二像素判定、三次额外更新和一百二十帧寿命；每次命中后由弹幕自行设置五帧免疫。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 120;
        }
        /// <summary>
        /// 前七个更新节拍只推进计数，之后以绿色火焰尘生成三粒一组的喷流。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center
                , (255 - Projectile.alpha) * 0.15f / 255f
                , (255 - Projectile.alpha) * 0.45f / 255f
                , (255 - Projectile.alpha) * 0.05f / 255f);
            if (Projectile.timeLeft > 120)
                Projectile.timeLeft = 120;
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
                    for (int index = 0; index < 3; index++)
                    {
                        int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                            , Projectile.position.Y), Projectile.width, Projectile.height, DustID.Terra
                            , Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f
                            , 100, default, 0.75f);
                        Dust dust = Main.dust[dustIndex];
                        if (Main.rand.NextBool(3))
                        {
                            dust.noGravity = true;
                            dust.scale *= 2f;
                            dust.velocity.X *= 2f;
                            dust.velocity.Y *= 2f;
                        }
                        else
                        {
                            dust.scale *= 0.75f;
                        }
                        dust.velocity.X *= 1.2f;
                        dust.velocity.Y *= 1.2f;
                        dust.scale *= dustScale;
                        dust.velocity += Projectile.velocity;
                        if (!dust.noGravity)
                            dust.velocity *= 0.5f;
                    }
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>命中后设置五帧玩家局部免疫，并施加大幅延长的原版火焰减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 5;
            target.AddBuff(BuffID.CursedInferno, 120);
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}
