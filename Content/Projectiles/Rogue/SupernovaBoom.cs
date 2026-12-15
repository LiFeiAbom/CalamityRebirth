using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 超新星大型爆炸：五列四行共二十帧动画，每四帧推进一格；
    /// 判定框四百零八乘四百一十，实际命中半径为二百零四点五像素。
    /// </summary>
    internal sealed class SupernovaBoom : ModProjectile
    {
        /// <summary>图集横向帧数。</summary>
        private const int HorizontalFrames = 5;
        /// <summary>图集纵向帧数。</summary>
        private const int VerticalFrames = 4;
        /// <summary>每帧持续更新次数。</summary>
        private const int FrameLength = 4;
        /// <summary>圆形角点命中半径。</summary>
        private const float ExplosionRadius = 204.5f;
        /// <summary>当前图集列索引。</summary>
        private int frameX;
        /// <summary>当前图集行索引。</summary>
        private int frameY;
        /// <summary>确保外部盗贼全局弹幕标记只在首个 AI 帧写入一次。</summary>
        private bool rogueMarked;
        /// <summary>
        /// 使用四百零八乘四百一十判定框、无限穿透、关闭物块碰撞并忽略水阻；
        /// 同一 NPC 使用十六帧本地命中冷却，确保整段动画中每二十帧可再次命中。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 408;
            Projectile.height = 410;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = FrameLength * HorizontalFrames * VerticalFrames / 5;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 每四次更新纵向推进一格，到达底部后回到第一行并换到下一列；
        /// 五列共二十帧全部播完后销毁，并持续提供半强度彩虹灯光。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter % FrameLength == FrameLength - 1)
            {
                frameY++;
                if (frameY >= VerticalFrames)
                {
                    frameX++;
                    frameY = 0;
                }
                if (frameX >= HorizontalFrames)
                    Projectile.Kill();
            }
            Lighting.AddLight(Projectile.Center, Main.DiscoR * 0.5f / 255f
                , Main.DiscoG * 0.5f / 255f, Main.DiscoB * 0.5f / 255f);
        }
        /// <summary>命中 NPC 时施加完整的混合元素减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>PvP 命中玩家时施加相同的混合元素减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>按五列四行图集裁取当前帧，以爆炸中心为锚点按原尺寸绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int frameWidth = texture.Width / HorizontalFrames;
            int frameHeight = texture.Height / VerticalFrames;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition
                + new Vector2(0f, Projectile.gfxOffY);
            Rectangle frame = new(frameX * frameWidth, frameY * frameHeight
                , frameWidth, frameHeight);
            Vector2 origin = new(frameWidth / 2f, frameHeight / 2f);
            Main.spriteBatch.Draw(texture, drawPosition, frame, Color.White
                , Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>取中心到目标矩形四角的最短距离，小于等于二百零四点五像素时命中。</summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Rectangle center = new((int)Projectile.Center.X, (int)Projectile.Center.Y, 1, 1);
            if (center.Intersects(targetHitbox))
                return true;
            float minimumDistance = Vector2.Distance(Projectile.Center, targetHitbox.TopLeft());
            minimumDistance = Math.Min(minimumDistance
                , Vector2.Distance(Projectile.Center, targetHitbox.TopRight()));
            minimumDistance = Math.Min(minimumDistance
                , Vector2.Distance(Projectile.Center, targetHitbox.BottomLeft()));
            minimumDistance = Math.Min(minimumDistance
                , Vector2.Distance(Projectile.Center, targetHitbox.BottomRight()));
            return minimumDistance <= ExplosionRadius;
        }
    }
}
