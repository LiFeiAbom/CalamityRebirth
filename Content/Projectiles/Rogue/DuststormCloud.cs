using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>普通沙尘云：四帧循环，一百二十帧后逐渐淡出并销毁。</summary>
    internal sealed class DuststormCloud : ModProjectile
    {
        /// <summary>配置四帧沙尘云动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        /// <summary>使用三十八乘十四判定、无限穿透、三千六百帧寿命和五帧静态同类免疫冷却。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 3600;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;
        }
        /// <summary>播放四帧循环，速度每帧乘零点九九五，一百二十帧后每帧淡出五点透明度。</summary>
        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Type])
                Projectile.frame = 0;
            Projectile.velocity *= 0.995f;
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] >= 120f)
            {
                if (Projectile.alpha < 255)
                {
                    Projectile.alpha += 5;
                    if (Projectile.alpha > 255)
                        Projectile.alpha = 255;
                }
                else if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.Kill();
                }
            }
            else if (Projectile.alpha > 80)
            {
                Projectile.alpha -= 30;
                if (Projectile.alpha < 80)
                    Projectile.alpha = 80;
            }
        }
    }
}
