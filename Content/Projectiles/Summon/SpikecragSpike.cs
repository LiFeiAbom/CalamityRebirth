using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>尖刺岩向上发射的短命尖刺弹幕。</summary>
    internal sealed class SpikecragSpike : ModProjectile
    {
        /// <summary>登记为哨兵攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.SentryShot[Type] = true;
        }
        /// <summary>设置六像素抛射体和六百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
        }
        /// <summary>让尖刺朝向速度方向并持续受到轻微重力。</summary>
        public override void AI()
        {
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y
                , Projectile.velocity.X) + MathHelper.PiOver2;
            Projectile.velocity.Y += 0.1f;
        }
    }
}
