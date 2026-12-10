using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// 绝学法杖法球：缓慢减速并搜索视野内敌人，定时向其发射追踪弹。
    /// </summary>
    internal sealed class FabOrb : ModProjectile
    {
        /// <summary>法球本体不可见，仅通过发射的追踪弹和粒子表现。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>配置 14×14 无穿透法球、300 帧寿命与魔法伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.Magic;
        }
        /// <summary>
        /// 先加速后以二速度封顶的经典运动，再在三百像素内收集至多二十个
        /// 有视线的敌人；约每二十五帧向随机目标发射一枚六速度追踪弹。
        /// </summary>
        public override void AI()
        {
            Projectile.velocity *= 1.01f;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = Projectile.velocity.X;
                Projectile.ai[1] = Projectile.velocity.Y;
            }
            if (Projectile.velocity.Length() > 2f)
                Projectile.velocity *= 0.98f;
            NPC[] targets = new NPC[20];
            int targetCount = 0;
            float nearestDistance = 300f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float distance = System.Math.Abs(Projectile.Center.X - npc.Center.X)
                    + System.Math.Abs(Projectile.Center.Y - npc.Center.Y);
                if (distance >= nearestDistance
                    || !Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                if (targetCount < targets.Length)
                    targets[targetCount++] = npc;
            }
            if (targetCount == 0)
                return;
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] <= 24f)
                return;
            Projectile.localAI[0] = 0f;
            NPC target = targets[Main.rand.Next(targetCount)];
            Vector2 spawn = Projectile.Center + Projectile.velocity * 4f;
            Vector2 velocity = (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 6f;
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, velocity
                    , ModContent.ProjectileType<FabBolt>(), Projectile.damage
                    , Projectile.knockBack, Projectile.owner);
            }
        }
    }
}
