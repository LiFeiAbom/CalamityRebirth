using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 神圣火柱：八十乘三百二十二判定的三列六行逐帧动画，
    /// 生成首帧把中心对齐到召唤落点，播放十八帧后自动消失。
    /// </summary>
    internal sealed class BlueFlamePillar : ModProjectile
    {
        /// <summary>当前动画列，范围零至二；每播放完六行推进一列。</summary>
        private int frameX;
        /// <summary>当前动画行，范围零至五；播放完三列后销毁弹幕。</summary>
        private int frameY;
        /// <summary>使用八十乘三百二十二判定、无限穿透、一百八十帧寿命并关闭物块碰撞。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 322;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 每七次更新中的第六次推进一格动画，三列六行共十八格播放完后销毁；
        /// 首帧把纵坐标上移半个高度，使贴图中心落在被搜索到的地面图格。
        /// </summary>
        public override void AI()
        {
            Projectile.frameCounter += 1;
            if (Projectile.frameCounter % 7 == 6)
            {
                frameY += 1;
                if (frameY >= 6)
                {
                    frameX += 1;
                    frameY = 0;
                }
                if (frameX >= 3)
                    Projectile.Kill();
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.position.Y -= Projectile.height / 2;
                Projectile.localAI[0] = 1f;
            }
        }
        /// <summary>
        /// 从三列六行的图集按当前行列裁剪单帧，以固定白色光照和原尺寸居中绘制；
        /// 绘制颜色和透明度直接由图集像素决定。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Projectiles/Rogue/BlueFlamePillar").Value;
            Rectangle frame = new(frameX * 80, frameY * 322, 80, 322);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, frame
                , Color.White, Projectile.rotation, Projectile.Size / 2f, 1f
                , SpriteEffects.None, 0f);
            return false;
        }
    }
}
