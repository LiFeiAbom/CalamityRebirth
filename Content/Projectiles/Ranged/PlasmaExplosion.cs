using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// Classic 1.2 等离子爆炸：四百乘四百友好判定、存在五帧、单目标一次本地命中。
    /// 每帧生成蓝色星尘爆散，并播放一次原版爆炸音效。
    /// </summary>
    internal sealed class PlasmaExplosion : ModProjectile
    {
        /// <summary>配置大范围短寿命等离子伤害场。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 400;
            Projectile.height = 400;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 1;
        }
        /// <summary>首帧播放爆炸音效，随后生成径向扩散的蓝焰尘。</summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.05f / 255f
                , (255 - Projectile.alpha) * 0.5f / 255f
                , (255 - Projectile.alpha) / 255f);
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item93, Projectile.position);
                Projectile.localAI[0]++;
            }
            int dustCount = 17;
            for (int i = 0; i < dustCount; i++)
            {
                float x = Main.rand.Next(-40, 41);
                float y = Main.rand.Next(-40, 41);
                float speed = Main.rand.Next(12, 36);
                float length = (float)Math.Sqrt(x * x + y * y);
                if (length <= 0f)
                    continue;
                float multiplier = speed / length;
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.FireworkFountain_Blue
                    , 0f, 0f, 100, default, 2f);
                Dust dust = Main.dust[index];
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11)
                    , Main.rand.Next(-10, 11));
                dust.velocity = new Vector2(x * multiplier, y * multiplier);
            }
        }
    }
}
