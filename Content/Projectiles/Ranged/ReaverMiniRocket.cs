using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>掠夺者迷你火箭：短暂减速后进行有限转向追踪，并在命中或消失时爆炸。</summary>
    internal sealed class ReaverMiniRocket : ModProjectile
    {
        /// <summary>设置 14×20 判定、200 帧寿命和远程伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 200;
            Projectile.DamageType = DamageClass.Ranged;
        }
        /// <summary>维护朝向和火焰尾迹，并在前 30 帧减速后开始追踪。</summary>
        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction =
                Utils.ToDirectionInt(Projectile.velocity.X > 0f);
            Projectile.rotation = Projectile.velocity.ToRotation()
                + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                + MathHelper.ToRadians(90f) * Projectile.direction;
            SpawnExhaustDust();
            if (Projectile.timeLeft > 170)
            {
                Projectile.velocity *= 0.9f;
                return;
            }
            float homingSpeed = MathHelper.Clamp(Projectile.ai[0] += 0.5f, 0f, 20f);
            Projectile.extraUpdates = TryHomeTowardsClosestNpc(Projectile, 2500f
                , homingSpeed, 10f) ? 1 : 0;
        }
        /// <summary>前 30 帧内每帧生成两组火焰和烟雾尾迹。</summary>
        private void SpawnExhaustDust()
        {
            for (int i = 0; i < 2; i++)
            {
                float dustX = i == 1 ? Projectile.velocity.X * 0.5f : 0f;
                float dustY = i == 1 ? Projectile.velocity.Y * 0.5f : 0f;
                Vector2 position = new(Projectile.position.X + 3f + dustX
                    , Projectile.position.Y + 3f + dustY);
                int fire = Dust.NewDust(position - Projectile.velocity * 0.5f, Projectile.width - 8
                    , Projectile.height - 8, DustID.Torch, 0f, 0f, 100, default, 1f);
                Main.dust[fire].scale *= 2f + Main.rand.Next(10) * 0.1f;
                Main.dust[fire].velocity *= 0.2f;
                Main.dust[fire].noGravity = true;
                int smoke = Dust.NewDust(position - Projectile.velocity * 0.5f
                    , Projectile.width - 8, Projectile.height - 8
                    , DustID.Smoke, 0f, 0f, 100, default, 0.5f);
                Main.dust[smoke].fadeIn = 1f + Main.rand.Next(5) * 0.1f;
                Main.dust[smoke].velocity *= 0.05f;
            }
        }
        /// <summary>在 2500 像素内选择最近敌人，并把单帧转向限制为 10 度。</summary>
        private static bool TryHomeTowardsClosestNpc(Projectile projectile, float range
            , float speed, float maxTurnDegrees)
        {
            NPC target = null;
            float bestDistance = range;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(projectile))
                    continue;
                float distance = Vector2.Distance(projectile.Center, npc.Center);
                if (distance >= bestDistance
                    || !Collision.CanHitLine(projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                bestDistance = distance;
                target = npc;
            }
            if (target is null || speed <= 0f)
                return false;
            float currentAngle = projectile.velocity.ToRotation();
            float targetAngle = (target.Center - projectile.Center).ToRotation();
            float difference = MathHelper.WrapAngle(targetAngle - currentAngle);
            float maxTurn = MathHelper.ToRadians(maxTurnDegrees);
            if (Math.Abs(difference) > maxTurn)
                targetAngle = currentAngle + Math.Sign(difference) * maxTurn;
            projectile.velocity = targetAngle.ToRotationVector2() * speed;
            return true;
        }
        /// <summary>出生后的前三帧隐藏贴图，避免在原武器枪口重复绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            return Projectile.timeLeft <= 197;
        }
        /// <summary>命中或寿命结束时扩大判定并结算一次范围爆炸。</summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 16;
            Projectile.position -= Projectile.Size * 0.5f;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            SpawnExplosionDust();
            SpawnExplosionGore();
        }
        /// <summary>生成 20 枚烟雾、60 枚火焰以及分裂火花尘。</summary>
        private void SpawnExplosionDust()
        {
            for (int i = 0; i < 20; i++)
            {
                int smoke = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , DustID.Smoke, 0f, 0f, 100, default, 2f);
                Main.dust[smoke].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[smoke].scale = 0.5f;
                    Main.dust[smoke].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 30; i++)
            {
                int fire = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , DustID.Torch, 0f, 0f, 100, default, 3f);
                Main.dust[fire].noGravity = true;
                Main.dust[fire].velocity *= 5f;
                fire = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , DustID.Torch, 0f, 0f, 100, default, 2f);
                Main.dust[fire].velocity *= 2f;
            }
        }
        /// <summary>按三档比例生成 12 个爆炸碎屑。</summary>
        private void SpawnExplosionGore()
        {
            Vector2 source = Projectile.Center - new Vector2(24f, 24f);
            for (int group = 0; group < 3; group++)
            {
                float scale = group == 0 ? 0.33f : group == 1 ? 0.66f : 1f;
                int type = Main.rand.Next(61, 64);
                SpawnGore(source, type, scale, -1f, -1f);
                SpawnGore(source, type, scale, 1f, -1f);
                SpawnGore(source, type, scale, -1f, 1f);
                SpawnGore(source, type, scale, 1f, 1f);
            }
        }
        /// <summary>生成一枚带固定对角速度的爆炸碎屑。</summary>
        private void SpawnGore(Vector2 source, int type, float scale, float x, float y)
        {
            int index = Gore.NewGore(Projectile.GetSource_Death(), source, default, type, 1f);
            Main.gore[index].velocity *= scale;
            Main.gore[index].velocity += new Vector2(x, y);
        }
    }
}
