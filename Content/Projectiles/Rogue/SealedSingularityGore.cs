using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 封印奇点碎片：受重力下落的旋转碎片，按参数切换三张外观并在消散时喷出尘粒。
    /// </summary>
    internal sealed class SealedSingularityGore : ModProjectile
    {
        /// <summary>使用二十五像素判定、友方盗贼伤害和三百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = 25;
            Projectile.height = 25;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>每帧按朝向旋转零点六弧度，并施加每帧零点二七、最高十六的重力加速度。</summary>
        public override void AI()
        {
            Projectile.rotation += 0.6f * Projectile.direction;
            Projectile.velocity.Y += 0.27f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
        }
        /// <summary>消失时播放挖掘音效，并在原位置生成四粒烟雾尘粒。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int splash = 0; splash < 4; splash++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke
                    , -Projectile.velocity.X * 0.15f, -Projectile.velocity.Y * 0.10f
                    , 150, default, 0.9f);
            }
        }
        /// <summary>按 ai[0] 选择默认、二号或三号碎片贴图，并围绕弹幕中心旋转绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture;
            switch (Projectile.ai[0])
            {
                case 1f:
                    texture = ModContent.Request<Texture2D>(
                        "CalamityRebirth/Content/Projectiles/Rogue/SealedSingularityGore2").Value;
                    break;
                case 2f:
                    texture = ModContent.Request<Texture2D>(
                        "CalamityRebirth/Content/Projectiles/Rogue/SealedSingularityGore3").Value;
                    break;
                default:
                    texture = TextureAssets.Projectile[Projectile.type].Value;
                    break;
            }
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition
                , new Rectangle?(new Rectangle(0, 0, texture.Width, texture.Height))
                , Projectile.GetAlpha(lightColor), Projectile.rotation
                , new Vector2(texture.Width / 2f, texture.Height / 2f), Projectile.scale
                , SpriteEffects.None, 0f);
            return false;
        }
    }
}
