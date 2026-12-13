using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>掠夺者生命裂片：由盗贼弹幕周期性生成，追踪最近敌人并造成通用伤害。</summary>
    internal sealed class ReaverLifeShard : ModProjectile
    {
        /// <summary>每枚裂片在盗贼倍率前使用的固定基础伤害。</summary>
        public const int BaseDamage = 60;
        /// <summary>使用工程通用隐形贴图，并通过叶绿尘显示运动轨迹。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>设置 20×20 判定、60 帧寿命和通用伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.tileCollide = true;
        }
        /// <summary>持续喷洒叶绿尘，并在五百像素内追踪带视线的最近敌人。</summary>
        public override void AI()
        {
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.Center, 1, 1, DustID.TerraBlade
                    , 0f, 0f, 0, default, 0.5f);
                dust.scale = 0.42f;
                dust.velocity *= 0.1f;
            }
            Projectile.extraUpdates = TryHomeInOnClosestNpc(Projectile, 500f, 15f, 20f) ? 1 : 0;
        }
        /// <summary>搜寻最近敌人并按惯性二十平滑转向。</summary>
        private static bool TryHomeInOnClosestNpc(Projectile projectile, float range
            , float speed, float inertia)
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
            if (target is null)
                return false;
            Vector2 desired = (target.Center - projectile.Center).SafeNormalize(Vector2.UnitY);
            projectile.velocity = (projectile.velocity * inertia + desired * speed) / (inertia + 1f);
            return true;
        }
    }
}
