using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// 绝学法杖主射线：高速、多次穿透和撞墙反弹，并沿路径持续生成法球。
    /// </summary>
    internal sealed class FabRay : ModProjectile
    {
        /// <summary>弹幕本体完全隐形，轨迹由法球和经典粉色尘埃呈现。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>
        /// 配置经典 8×8 判定、20 穿透、100 次额外更新和 600 帧寿命。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 20;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 0;
        }
        /// <summary>
        /// 每九次更新生成一个减速法球；飞行十六次更新后持续生成两枚经典粉色尘埃。
        /// </summary>
        public override void AI()
        {
            Projectile.localAI[1]++;
            if (Projectile.localAI[1] >= 9f && Projectile.owner == Main.myPlayer)
            {
                Projectile.localAI[1] = 0f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Projectile.velocity * 0.35f, ModContent.ProjectileType<FabOrb>()
                    , Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] <= 16f)
                return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 dustPosition = Projectile.position - Projectile.velocity * (i * 0.25f);
                Projectile.alpha = 255;
                int dustIndex = Dust.NewDust(dustPosition, 1, 1, DustID.BoneTorch);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.position = dustPosition;
                dust.scale = Main.rand.Next(70, 110) * 0.013f;
                dust.velocity *= 0.2f;
            }
        }
        /// <summary>每次撞墙消耗一次穿透；仍有穿透时反转发生碰撞的速度轴。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.penetrate--;
            if (Projectile.penetrate <= 0)
            {
                Projectile.Kill();
                return false;
            }
            Projectile.ai[0] += 0.1f;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
    }
}
