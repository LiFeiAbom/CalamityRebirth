using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>掠夺者宝珠攻击标记：单帧内随机选择视线敌人并生成一道召唤光束。</summary>
    internal sealed class ReaverOrbAttack : ModProjectile
    {
        /// <summary>使用工程通用隐形贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>设置单帧、无限穿透和召唤伤害类型的隐形标记。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
        }
        /// <summary>收集最多五个可见敌人并随机向其中一个发射八速光束。</summary>
        public override void AI()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            NPC[] targets = new NPC[5];
            int targetCount = 0;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float extraDistance = npc.width * 0.5f + npc.height * 0.5f;
                if (Vector2.Distance(Projectile.Center, npc.Center) >= 1500f + extraDistance
                    || !Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                targets[targetCount++] = npc;
                if (targetCount >= targets.Length)
                    break;
            }
            if (targetCount <= 0)
                return;
            NPC target = targets[Main.rand.Next(targetCount)];
            Vector2 spawnPosition = Projectile.Center + Projectile.velocity * 4f;
            Vector2 velocity = (target.Center - spawnPosition).SafeNormalize(Vector2.UnitY) * 8f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPosition, velocity
                , ModContent.ProjectileType<ReaverOrbBeam>(), Projectile.damage
                , Projectile.knockBack, Projectile.owner);
        }
    }
}
