using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>光弹死亡后生成的追踪火花，使用三帧贴图并按帧选择彩色尘埃。</summary>
    internal sealed class ExoSpark : ModProjectile
    {
        /// <summary>三帧分别对应的尘埃类型。</summary>
        private static readonly int[] FrameToDustIDTable = { 107, 234, 269 };
        /// <summary>追踪速度惯性。</summary>
        private const float HomingInertia = 10f;
        /// <summary>最大追踪距离。</summary>
        private const float MaxTargetDistance = 750f;
        /// <summary>三帧贴图由同名资源加载。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }
        /// <summary>使用二十八乘十四判定、一次穿透和六百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        /// <summary>首次更新固定随机帧，随后追踪最近目标并生成圆形尘埃轮廓。</summary>
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.frame = Main.rand.Next(3);
                Projectile.localAI[0] = 1f;
                Projectile.netUpdate = true;
            }
            NPC target = ExoProjectileHelper.FindClosestTarget(Projectile.Center
                , MaxTargetDistance);
            if (target is not null)
            {
                Projectile.velocity = (Projectile.velocity * (HomingInertia - 1f)
                    + Projectile.DirectionTo(target.Center) * 16f) / HomingInertia;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!Main.dedServ)
                GenerateCircularDust();
        }
        /// <summary>沿旋转椭圆生成十二粒零速度尘埃。</summary>
        private void GenerateCircularDust()
        {
            for (int index = 0; index < 12; index++)
            {
                float angle = index / 12f * MathHelper.TwoPi;
                Vector2 spawnPosition = Projectile.Center
                    + angle.ToRotationVector2().RotatedBy(Projectile.rotation)
                    * new Vector2(10f, 6f);
                Dust dust = Dust.NewDustPerfect(spawnPosition
                    , FrameToDustIDTable[Projectile.frame]);
                dust.velocity = Vector2.Zero;
                dust.scale = 0.5f;
                dust.noGravity = true;
            }
        }
        /// <summary>命中施加六十帧灾厄减益与一百二十帧原版减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => ExoProjectileHelper.ApplySparkDebuffs(target);
    }
}
