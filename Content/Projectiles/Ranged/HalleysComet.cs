using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 哈雷彗星：高更新率、十次穿透的透明火焰弹体，命中 NPC 与玩家均施加夜魇。
    /// </summary>
    internal sealed class HalleysComet : ModProjectile
    {
        /// <summary>复用项目内透明贴图，彗星轮廓由紫色火焰尘埃构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用十二像素判定、十次穿透、十次额外更新和六百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 10;
            Projectile.extraUpdates = 10;
            Projectile.timeLeft = 600;
        }
        /// <summary>
        /// 弹体持续放大至最多约一点五倍；前五个更新节拍只推进计数，之后持续生成紫色火焰尾迹。
        /// </summary>
        public override void AI()
        {
            if (Projectile.scale <= 1.5f)
                Projectile.scale *= 1.01f;
            Lighting.AddLight(Projectile.Center
                , (255 - Projectile.alpha) * 0.35f / 255f
                , 0f
                , (255 - Projectile.alpha) * 0.45f / 255f);
            if (Projectile.ai[0]++ > 5f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 6f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 7f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 8f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                for (int index = 0; index < 3; index++)
                {
                    int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                        , Projectile.height, DustID.BubbleBurst_Blue, Projectile.velocity.X * 0.2f
                        , Projectile.velocity.Y * 0.2f, 1, default, 1f);
                    Dust dust = Main.dust[dustIndex];
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 1.75f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    else
                    {
                        dust.scale *= 0.5f;
                    }
                    dust.velocity.X *= 1.2f;
                    dust.velocity.Y *= 1.2f;
                    dust.scale *= dustScale;
                    dust.velocity += Projectile.velocity;
                    if (!dust.noGravity)
                        dust.velocity *= 0.5f;
                }
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>命中 NPC 时施加三百帧夜魇减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "Nightwither", 300);
        }
        /// <summary>PvP 命中沿用目标版的夜魇施加路径。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "Nightwither", 300);
        }
    }
}
