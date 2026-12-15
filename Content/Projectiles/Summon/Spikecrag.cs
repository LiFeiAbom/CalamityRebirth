using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>尖刺岩法杖召唤的固定哨兵，落地后周期性向上发射尖刺。</summary>
    internal sealed class Spikecrag : ModProjectile
    {
        /// <summary>注册四帧动画和哨兵目标选择支持。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }
        /// <summary>设置哨兵尺寸、生命周期和召唤伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 42;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Summon;
        }
        /// <summary>更新落体、动画、动态召唤伤害和十帧一轮的尖刺攻击。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            ProjUtil.RefreshMinionDamage(Projectile, player);
            ProjUtil.AnimateProjectile(Projectile, 4, 4);
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.5f, 10f);
            ProjUtil.StickToTiles(Projectile, false, false);
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                return;
            }
            bool hasTarget = false;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float extraDistance = npc.width / 2f + npc.height / 2f;
                if (Vector2.Distance(npc.Center, Projectile.Center) >= 1000f + extraDistance
                    || !Collision.CanHit(Projectile.position, Projectile.width
                        , Projectile.height, npc.position, npc.width, npc.height))
                    continue;
                hasTarget = true;
                break;
            }
            if (!hasTarget || Projectile.owner != Main.myPlayer)
                return;
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] % 10f != 0f)
                return;
            int amount = Main.rand.Next(5, 8);
            for (int i = 0; i < amount; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-10f, 10f)
                    , Main.rand.NextFloat(-15f, -8f));
                Vector2 spawn = new(Projectile.oldPosition.X + Projectile.width / 2f
                    , Projectile.oldPosition.Y + Projectile.height / 2f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, velocity
                    , ModContent.ProjectileType<SpikecragSpike>(), Projectile.damage
                    , Projectile.knockBack, Projectile.owner);
            }
        }
        /// <summary>哨兵不会因撞到方块而消失。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity) => false;
        /// <summary>尖刺岩本体不造成接触伤害。</summary>
        public override bool? CanDamage() => false;
    }
}
