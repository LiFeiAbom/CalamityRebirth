using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>太阳神精灵发射的无贴图高速光束。</summary>
    internal sealed class SolarBeam : ModProjectile
    {
        /// <summary>复用工程通用隐形贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>登记为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置高更新频率、单次穿透和二百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Ray;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 220;
            Projectile.timeLeft = 200;
        }
        /// <summary>沿速度反方向连续生成四枚太阳尘。</summary>
        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] <= 9f)
                return;
            Projectile.alpha = 255;
            for (int i = 0; i < 4; i++)
            {
                Vector2 position = Projectile.position - Projectile.velocity * (i * 0.25f);
                int dust = Dust.NewDust(position, 1, 1, DustID.SolarFlare
                    , 0f, 0f, 0, default, 1f);
                Main.dust[dust].position = position;
                Main.dust[dust].scale = Main.rand.Next(70, 110) * 0.013f;
                Main.dust[dust].velocity *= 0.2f;
            }
        }
    }
}
