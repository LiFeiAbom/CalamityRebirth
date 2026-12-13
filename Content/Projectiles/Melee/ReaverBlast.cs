using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>掠夺者爆炸：近战弹幕命中后生成的范围伤害并施加诅咒狱火。</summary>
    internal sealed class ReaverBlast : ModProjectile
    {
        /// <summary>设置无碰撞的一击爆炸弹幕、60 帧寿命和近战伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;
        }
        /// <summary>维持绿色照明并按原版爆炸 AI 逐步扩大和消散尘团。</summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.1f / 255f
                , (255 - Projectile.alpha) * 0.15f / 255f, (255 - Projectile.alpha) * 0.015f / 255f);
            float dustCount = 25f * 0.7f;
            Projectile.ai[0] += 4f;
            for (int i = 0; i < dustCount; i++)
            {
                float offsetX = Main.rand.Next(-10, 11);
                float offsetY = Main.rand.Next(-10, 11);
                float speed = Main.rand.Next(3, 9);
                float length = (float)Math.Sqrt(offsetX * offsetX + offsetY * offsetY);
                if (length > 0f)
                {
                    offsetX *= speed / length;
                    offsetY *= speed / length;
                }
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.GreenFairy, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[dustIndex];
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11)
                    , Main.rand.Next(-10, 11));
                dust.velocity = new Vector2(offsetX, offsetY);
            }
        }
        /// <summary>NPC 命中附加 120 帧诅咒狱火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.CursedInferno, 120);
        }
        /// <summary>PvP 命中使用相同诅咒狱火持续时间。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (info.PvP)
                target.AddBuff(BuffID.CursedInferno, 120);
        }
    }
}
