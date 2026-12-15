using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>潜行沙尘云：复用普通沙尘云贴图，速度衰减更慢、命中冷却更短、淡出更慢。</summary>
    internal sealed class DuststormCloudStealth : ModProjectile
    {
        /// <summary>复用普通沙尘云的正式四帧贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/Rogue/DuststormCloud";
        /// <summary>配置四帧沙尘云动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        /// <summary>使用三十八乘十四判定、三千六百帧寿命和四帧静态同类免疫冷却。</summary>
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
            Projectile.idStaticNPCHitCooldown = 4;
        }
        /// <summary>播放四帧循环，速度每帧乘零点九九八，一百二十帧后每帧淡出三点透明度。</summary>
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
            Projectile.velocity *= 0.998f;
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] >= 120f)
            {
                if (Projectile.alpha < 255)
                {
                    Projectile.alpha += 3;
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
