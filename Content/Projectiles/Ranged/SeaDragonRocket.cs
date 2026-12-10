using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// Classic 1.4.2.101 海龙火箭：十八乘十八本体、短暂追踪飞行、末段扩展为二百乘二百范围。
    /// 死亡时生成二至三枚原版火焰弹幕，每枚继承火箭伤害的百分之三十三。
    /// </summary>
    internal sealed class SeaDragonRocket : ModProjectile
    {
        /// <summary>追踪时尝试达到的目标速度。</summary>
        private const float HomingSpeed = 24f;
        /// <summary>火箭首次生成时播放一次推进音效。</summary>
        private const float InitialSoundFlag = 0f;
        /// <summary>使用十八乘十八判定、一次穿透和九十五帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 95;
            Projectile.DamageType = DamageClass.Ranged;
        }
        /// <summary>
        /// 首帧生成五枚火焰尘并播放推进音效；末三帧把本体扩展为范围爆炸判定。
        /// 非末段阶段持续生成烟雾与火花，并在六百像素内寻找首个可直线命中的敌怪平滑转向。
        /// </summary>
        public override void AI()
        {
            if (Projectile.ai[1] == InitialSoundFlag)
            {
                for (int i = 0; i < 5; i++)
                {
                    int fire = Dust.NewDust(Projectile.position, Projectile.width
                        , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f);
                    Main.dust[fire].velocity *= 3f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[fire].scale = 0.5f;
                        Main.dust[fire].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                    }
                }
                Projectile.ai[1] = 1f;
                SoundEngine.PlaySound(SoundID.Item109, Projectile.position);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.tileCollide = false;
                Projectile.ai[1] = InitialSoundFlag;
                Projectile.alpha = 255;
                Projectile.position = Projectile.Center;
                Projectile.width = 200;
                Projectile.height = 200;
                Projectile.position -= Projectile.Size * 0.5f;
                Projectile.knockBack = 10f;
            }
            else
            {
                SpawnFlightDust();
                HomeInOnTarget();
            }
        }
        /// <summary>高速阶段每帧生成两层火箭尾迹，分别使用火焰与烟雾尘。</summary>
        private void SpawnFlightDust()
        {
            if (Math.Abs(Projectile.velocity.X) < 8f && Math.Abs(Projectile.velocity.Y) < 8f)
                return;
            for (int layer = 0; layer < 2; layer++)
            {
                Vector2 offset = layer == 1 ? Projectile.velocity * 0.5f : Vector2.Zero;
                int fire = Dust.NewDust(new Vector2(Projectile.position.X + 3f + offset.X
                    , Projectile.position.Y + 3f + offset.Y) - Projectile.velocity * 0.5f
                    , Projectile.width - 8, Projectile.height - 8, DustID.Torch
                    , 0f, 0f, 100, default, 1f);
                Main.dust[fire].scale *= 2f + Main.rand.Next(10) * 0.1f;
                Main.dust[fire].velocity *= 0.2f;
                Main.dust[fire].noGravity = true;
                int smoke = Dust.NewDust(new Vector2(Projectile.position.X + 3f + offset.X
                    , Projectile.position.Y + 3f + offset.Y) - Projectile.velocity * 0.5f
                    , Projectile.width - 8, Projectile.height - 8, DustID.Smoke
                    , 0f, 0f, 100, default, 0.5f);
                Main.dust[smoke].fadeIn = 1f + Main.rand.Next(5) * 0.1f;
                Main.dust[smoke].velocity *= 0.05f;
            }
        }
        /// <summary>
        /// 在六百像素的曼哈顿距离内选择首个可直线命中的敌怪。
        /// 转向使用二十比一的旧速度权重，使其保持火箭惯性而不会瞬间贴脸转向。
        /// </summary>
        private void HomeInOnTarget()
        {
            float targetX = Projectile.Center.X;
            float targetY = Projectile.Center.Y;
            float bestDistance = 600f;
            bool found = false;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.CanBeChasedBy(Projectile) || !Collision.CanHit(Projectile.Center
                    , 1, 1, npc.Center, 1, 1))
                    continue;
                float distance = Math.Abs(Projectile.Center.X - npc.Center.X)
                    + Math.Abs(Projectile.Center.Y - npc.Center.Y);
                if (distance >= bestDistance)
                    continue;
                bestDistance = distance;
                targetX = npc.Center.X;
                targetY = npc.Center.Y;
                found = true;
            }
            if (!found)
                return;
            Vector2 desired = new Vector2(targetX - Projectile.Center.X
                , targetY - Projectile.Center.Y).SafeNormalize(Vector2.Zero) * HomingSpeed;
            Projectile.velocity = (Projectile.velocity * 20f + desired) / 21f;
        }
        /// <summary>
        /// 死亡时播放爆炸音效，生成十五枚烟雾与二十五组成对火焰尘，
        /// 随后在世界坐标生成二至三枚原版火焰弹幕，每枚造成火箭伤害的百分之三十三。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item110, Projectile.position);
            Projectile.position = Projectile.Center;
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.position -= Projectile.Size * 0.5f;
            for (int i = 0; i < 15; i++)
            {
                int smoke = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 2f);
                Main.dust[smoke].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[smoke].scale = 0.5f;
                    Main.dust[smoke].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 25; i++)
            {
                int fire = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3f);
                Main.dust[fire].noGravity = true;
                Main.dust[fire].velocity *= 5f;
                fire = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f);
                Main.dust[fire].velocity *= 2f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            int fragmentCount = Main.rand.Next(2, 4);
            for (int i = 0; i < fragmentCount; i++)
            {
                Vector2 direction = new Vector2(Main.rand.Next(-100, 101)
                    , Main.rand.Next(-100, 101));
                while (direction == Vector2.Zero)
                    direction = new Vector2(Main.rand.Next(-100, 101), Main.rand.Next(-100, 101));
                direction.Normalize();
                direction *= Main.rand.Next(70, 101) * 0.1f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis()
                    , Projectile.oldPosition.X + Projectile.width / 2f
                    , Projectile.oldPosition.Y + Projectile.height / 2f, direction.X
                    , direction.Y, Main.rand.Next(400, 403), (int)(Projectile.damage * 0.33f)
                    , 0f, Projectile.owner);
            }
        }
    }
}
