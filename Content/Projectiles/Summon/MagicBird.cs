using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法帽随机释放的七帧动画魔法鸟，出生三十帧后开始追踪敌人。</summary>
    internal sealed class MagicBird : ModProjectile
    {
        /// <summary>注册七帧动画、四帧历史轨迹和召唤攻击标签。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 7;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置三秒寿命、无方块碰撞、一次额外更新和完全透明出生状态。</summary>
        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 180;
        }
        /// <summary>播放翅膀动画、淡入、周期性释放魔法尘并在延迟后追踪目标。</summary>
        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction
                = Projectile.velocity.X > 0f ? 1 : -1;
            Projectile.rotation = Projectile.velocity.ToRotation()
                + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi);
            ProjUtil.AnimateProjectile(Projectile, 7, 6);
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] >= 20f)
            {
                Vector2 velocity = Projectile.velocity * Main.rand.NextFloat(0.3f, 0.6f);
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.IceRod
                    , velocity.X, velocity.Y, 50, default, 1.2f);
                Main.dust[dust].noGravity = true;
                Projectile.ai[0] = 0f;
            }
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] > 30f)
                HomeTowardsTarget();
            if (Projectile.alpha > 0)
                Projectile.alpha = System.Math.Max(0, Projectile.alpha - 15);
        }
        /// <summary>按十五比一平滑权重追踪指定目标或范围内最近敌人。</summary>
        private void HomeTowardsTarget()
        {
            Player player = Main.player[Projectile.owner];
            int targetIndex = -1;
            float maxRange = MagicHat.Range;
            bool foundTarget = false;
            if (player.HasMinionAttackTargetNPC)
            {
                NPC selected = Main.npc[player.MinionAttackTargetNPC];
                if (selected.CanBeChasedBy(Projectile))
                {
                    float distance = Vector2.Distance(Projectile.Center, selected.Center);
                    if (distance < maxRange)
                    {
                        targetIndex = player.MinionAttackTargetNPC;
                        maxRange = distance;
                        foundTarget = true;
                    }
                }
            }
            if (!foundTarget)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.CanBeChasedBy(Projectile))
                        continue;
                    float distance = Vector2.Distance(Projectile.Center, npc.Center);
                    if (distance >= maxRange)
                        continue;
                    targetIndex = i;
                    maxRange = distance;
                    foundTarget = true;
                }
            }
            if (!foundTarget)
                return;
            Vector2 desired = (Main.npc[targetIndex].Center - Projectile.Center)
                .SafeNormalize(Vector2.Zero) * 32f;
            Projectile.velocity = (Projectile.velocity * 15f + desired) / 16f;
        }
        /// <summary>消失时释放十枚冰蓝魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.IceRod
                    , velocity.X, velocity.Y, 50, default, 1.2f);
                Main.dust[dust].noGravity = true;
            }
        }
        /// <summary>以黄色发光通道绘制鸟体。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(255, 239, 0, Projectile.alpha);
        /// <summary>绘制四帧历史轨迹和当前动画帧。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile
                , ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }
}
