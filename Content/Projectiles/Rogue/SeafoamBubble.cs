using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>海沫炸弹生成的海沫泡：持续淡入放大，每六十个更新节拍翻倍伤害。</summary>
    internal sealed class SeafoamBubble : ModProjectile
    {
        /// <summary>使用共享珊瑚泡贴图，不新增同名或空贴图资源。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/Rogue/CoralBubble";
        /// <summary>使用二十八像素判定、三次穿透、一百八十帧寿命和三十帧命中冷却。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.scale = 1f;
            Projectile.localNPCHitCooldown = 30;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>淡入至透明度五十，每帧略微放大，并在第 60、120、180 节拍将伤害翻倍。</summary>
        public override void AI()
        {
            Projectile.ai[0] += 1f;
            if (Projectile.alpha < 50)
                Projectile.alpha = 50;
            else if (Projectile.alpha > 50)
                Projectile.alpha -= 10;
            Projectile.scale += 0.002f;
            if (Projectile.ai[0] % 60 == 0)
                Projectile.damage *= 2;
        }
        /// <summary>消散时播放水泡音效并沿圆形向外爆发二十五粒水尘。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.position);
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 60;
            Projectile.position -= Projectile.Size * 0.5f;
            for (int index = 0; index < 25; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.Center, Projectile.width
                    , Projectile.height, DustID.Rain, 0f, 0f, 0, default, 1f);
                Main.dust[dustIndex].position = (Main.dust[dustIndex].position
                    + Projectile.position) / 2f;
                Main.dust[dustIndex].velocity = new Vector2(Main.rand.Next(-100, 101)
                    , Main.rand.Next(-100, 101));
                Main.dust[dustIndex].velocity.Normalize();
                Main.dust[dustIndex].velocity *= Main.rand.Next(1, 30) * 0.1f;
                Main.dust[dustIndex].alpha = Projectile.alpha;
            }
        }
    }
}
