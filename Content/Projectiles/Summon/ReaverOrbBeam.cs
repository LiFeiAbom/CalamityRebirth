using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>掠夺者宝珠光束：高更新频率的绿色穿透光束，命中后施加中毒。</summary>
    internal sealed class ReaverOrbBeam : ModProjectile
    {
        /// <summary>使用工程通用隐形贴图并由尘粒构成视觉。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>设置 4×4 判定、70 次额外更新和召唤伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.extraUpdates = 70;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.friendly = true;
            Projectile.timeLeft = 500;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }
        /// <summary>出生时生成绿色闪光，并每三帧留下两层尾迹尘。</summary>
        public override void AI()
        {
            if (Projectile.timeLeft == 500)
                SpawnBloomDust(22, 4.5f);
            if (Projectile.timeLeft % 3 == 0 && Projectile.timeLeft < 499)
            {
                SpawnTrailDust(Color.Green, 1.8f);
                SpawnTrailDust(Color.ForestGreen, 1.3f);
            }
        }
        /// <summary>在光束头部生成青绿色散开尘粒。</summary>
        private void SpawnBloomDust(int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center
                    , DustID.GreenFairy, Main.rand.NextVector2CircularEdge(1f, 1f)
                        * Main.rand.NextFloat(0.2f, speed), 0
                    , Color.Lerp(Color.YellowGreen, Color.ForestGreen, Main.rand.NextFloat())
                    , Main.rand.NextFloat(0.8f, 1.5f));
                dust.noGravity = true;
            }
        }
        /// <summary>沿光束反向生成短小尾迹尘。</summary>
        private void SpawnTrailDust(Color color, float scale)
        {
            Dust dust = Dust.NewDustPerfect(Projectile.Center
                , DustID.GreenFairy, -Projectile.velocity * 0.05f
                    + Main.rand.NextVector2Circular(0.8f, 0.8f), 0, color, scale);
            dust.noGravity = true;
        }
        /// <summary>消失时释放少量绿色碎尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center
                    + Main.rand.NextVector2Circular(4f, 4f), DustID.GreenFairy
                    , Projectile.velocity * 2f * Main.rand.NextFloat(0.1f, 0.9f), 0
                    , Color.Green, Main.rand.NextFloat(0.3f, 0.5f));
                dust.noGravity = true;
            }
        }
        /// <summary>NPC 命中施加 90 帧中毒，并在造成有效伤害后结束光束。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 90);
            if (hit.Damage > 1)
                Projectile.Kill();
        }
        /// <summary>PvP 命中使用相同中毒时长。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!info.PvP)
                return;
            target.AddBuff(BuffID.Poisoned, 90);
            if (info.Damage > 1)
                Projectile.Kill();
        }
    }
}
