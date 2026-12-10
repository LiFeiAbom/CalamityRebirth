using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// 绝学法杖追踪弹：高速不可见弹幕，以粉色 Bone Torch 尘埃形成轨迹。
    /// </summary>
    internal sealed class FabBolt : ModProjectile
    {
        /// <summary>追踪弹本体不可见，视觉完全由尘埃承担。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>配置经典 4×4 判定、100 次额外更新和 90 帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.extraUpdates = 100;
            Projectile.friendly = true;
            Projectile.timeLeft = 90;
            Projectile.DamageType = DamageClass.Magic;
        }
        /// <summary>从第五次更新开始，每次更新生成一枚粉色无重力尘埃。</summary>
        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] <= 4f)
                return;
            Vector2 dustPosition = Projectile.position - Projectile.velocity * 0.25f;
            Projectile.alpha = 255;
            int dustIndex = Dust.NewDust(dustPosition, 1, 1, DustID.BoneTorch);
            Dust dust = Main.dust[dustIndex];
            dust.noGravity = true;
            dust.position = dustPosition;
            dust.scale = Main.rand.Next(70, 110) * 0.013f;
            dust.velocity *= 0.2f;
        }
    }
}
