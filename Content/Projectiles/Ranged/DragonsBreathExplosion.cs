using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 龙息弹丸的五帧龙焰爆炸，使用八乘八初始判定并按随机倍率扩展到最终范围。
    /// 爆炸仅允许同一目标命中一次，残留六十帧用于播放完整五帧动画。
    /// </summary>
    internal sealed class DragonsBreathExplosion : ModProjectile
    {
        /// <summary>注册五帧爆炸动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }
        /// <summary>配置无限穿透、无地形碰撞和单目标一次本地命中。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 600;
        }
        /// <summary>
        /// 逐帧扩大爆炸判定和缩放，推进五帧动画并淡入。
        /// 第一帧把本体扩展到约五十二乘随机倍率，并生成分层烟尘与火焰尘。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.6f);
            Projectile.ai[1] += 0.01f;
            Projectile.scale = Projectile.ai[1] * 0.5f;
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= Main.projFrames[Type] * 3)
            {
                Projectile.Kill();
                return;
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                    Projectile.hide = true;
            }
            Projectile.alpha -= 63;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
            if (Projectile.ai[0] != 1f)
                return;
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(52f * Projectile.scale);
            Projectile.Center = Projectile.position;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            SpawnExplosionDust();
        }
        /// <summary>生成四枚中心烟尘、十组双向火焰烟尘，以及沿速度和垂直方向扩散的额外尘。</summary>
        private void SpawnExplosionDust()
        {
            for (int i = 0; i < 4; i++)
            {
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
                Main.dust[index].position = Projectile.Center + Vector2.UnitY
                    .RotatedByRandom(Math.PI) * (float)Main.rand.NextDouble()
                    * Projectile.width / 2f;
            }
            for (int i = 0; i < 10; i++)
            {
                int fire = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 200, default, 2.7f);
                Dust dust = Main.dust[fire];
                dust.position = Projectile.Center + Vector2.UnitY.RotatedByRandom(Math.PI)
                    * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                dust.noGravity = true;
                dust.velocity *= 3f;
                Dust smoke = Main.dust[Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.5f)];
                smoke.position = dust.position;
                smoke.noGravity = true;
                smoke.velocity *= 2f;
                smoke.fadeIn = 2.5f;
            }
            for (int i = 0; i < 5; i++)
            {
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 0, default, 2.7f);
                Dust dust = Main.dust[index];
                dust.position = Projectile.Center + Vector2.UnitX.RotatedByRandom(Math.PI)
                    .RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 2f;
                dust.noGravity = true;
                dust.velocity *= 3f;
            }
            for (int i = 0; i < 10; i++)
            {
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Smoke, 0f, 0f, 0, default, 1.5f);
                Dust dust = Main.dust[index];
                dust.position = Projectile.Center + Vector2.UnitX.RotatedByRandom(Math.PI)
                    .RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 2f;
                dust.noGravity = true;
                dust.velocity *= 3f;
            }
        }
        /// <summary>第一帧隐藏原始八乘八贴图，从第二帧开始交回默认五帧绘制。</summary>
        public override bool PreDraw(ref Color lightColor) => Projectile.ai[0] > 1f;
        /// <summary>使用半透明白色叠加，保留龙焰爆炸的高亮核心。</summary>
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 127);
        /// <summary>NPC 命中施加一百八十帧原版着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
        /// <summary>PvP 玩家使用同样的着火时长。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
    }
}
