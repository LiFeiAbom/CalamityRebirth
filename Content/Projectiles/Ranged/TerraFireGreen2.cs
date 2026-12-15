using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 元素喷发的彩虹火焰：无贴图、二次穿透，命中时混合施加多种火焰类减益。
    /// </summary>
    internal sealed class TerraFireGreen2 : ModProjectile
    {
        /// <summary>复用项目内透明贴图，火焰轮廓由彩虹变色尘埃构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用十二像素判定、二次穿透、九帧本地免疫和九十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 2;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 9;
        }
        /// <summary>
        /// 前七个更新节拍只推进计数，之后以当前循环色生成每轮两粒彩虹火焰尘。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.15f, 0.45f, 0f);
            if (Projectile.ai[0] > 7f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 8f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 9f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 10f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                if (Main.rand.NextBool(2))
                {
                    for (int index = 0; index < 2; index++)
                    {
                        int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                            , Projectile.position.Y), Projectile.width, Projectile.height
                            , DustID.RainbowTorch, Projectile.velocity.X * 0.2f
                            , Projectile.velocity.Y * 0.2f, 100
                            , new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), 0.75f);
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
                            dust.noGravity = true;
                            dust.scale *= 0.5f;
                        }
                        dust.velocity.X *= 1.2f;
                        dust.velocity.Y *= 1.2f;
                        dust.scale *= dustScale;
                        dust.velocity += Projectile.velocity;
                    }
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>
        /// 命中混合施加瘟疫、诅咒狱火、硫火、着火了、冰河状态和霜冻。
        /// 灾厄减益通过弱依赖查找，任一分支缺失时保留其余原版减益。
        /// </summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 120);
            target.AddBuff(BuffID.CursedInferno, 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 120);
            target.AddBuff(BuffID.OnFire, 300);
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", 120);
            target.AddBuff(BuffID.Frostburn, 300);
        }
    }
}
