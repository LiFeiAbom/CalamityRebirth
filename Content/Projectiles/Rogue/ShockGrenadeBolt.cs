using System;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 电击手雷弹：四帧电弧动画、三次穿透、一百二十帧寿命；
    /// 剩余寿命低于五十五帧后启用物块碰撞，潜行形态会持续转向最近的合法敌怪。
    /// </summary>
    internal sealed class ShockGrenadeBolt : ModProjectile
    {
        /// <summary>单帧电弧图宽度。</summary>
        private const int FrameWidth = 12;
        /// <summary>单帧电弧图高度。</summary>
        private const int FrameHeight = 26;
        /// <summary>电弧循环帧数。</summary>
        private const int FrameCount = 4;
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>注册四帧电弧动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FrameCount;
        }
        /// <summary>
        /// 使用十像素判定、三次穿透、一百二十帧寿命；初始关闭物块碰撞，
        /// 由 AI 在剩余寿命低于五十五帧后启用。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；每七次更新推进一格并循环，朝向沿速度方向向上旋转八十九度；
        /// 剩余寿命低于五十五帧后启用物块碰撞，潜行形态每帧向最近合法敌怪追加二次追踪速度，
        /// 并把总速度限制为十。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.frame = 0;
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y
                , Projectile.velocity.X) + 1.57f;
            if (Projectile.timeLeft < 55)
                Projectile.tileCollide = true;
            if (Projectile.ai[1] != 1f)
                return;
            float minDistance = 999f;
            int targetIndex = 0;
            for (int index = 0; index < Main.npc.Length; index++)
            {
                NPC npc = Main.npc[index];
                if (!npc.CanBeChasedBy(Projectile, false))
                    continue;
                float distance = (Projectile.Center - npc.Center).Length();
                if (distance >= minDistance)
                    continue;
                minDistance = distance;
                targetIndex = index;
            }
            if (minDistance >= 999f)
                return;
            Vector2 velocityNew = Main.npc[targetIndex].Center - Projectile.Center;
            velocityNew.Normalize();
            velocityNew *= 2f;
            Projectile.velocity += velocityNew;
            if (Projectile.velocity.Length() > 10f)
            {
                Projectile.velocity.Normalize();
                Projectile.velocity *= 10f;
            }
        }
        /// <summary>命中 NPC 时施加一百八十帧带电。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 180);
        }
        /// <summary>PvP 命中同样施加一百八十帧带电。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 180);
        }
        /// <summary>
        /// 根据首 AI 参数选择两张电弧贴图之一，并从纵向四帧图集中裁剪当前帧，
        /// 以固定白色、原尺寸和居中锚点绘制。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            string texturePath = Projectile.ai[0] == 0f
                ? "CalamityRebirth/Content/Projectiles/Rogue/ShockGrenadeBolt"
                : "CalamityRebirth/Content/Projectiles/Rogue/ShockGrenadeBolt2";
            Texture2D texture = ModContent.Request<Texture2D>(texturePath).Value;
            Rectangle frame = new(0, FrameHeight * Projectile.frame, FrameWidth, FrameHeight);
            Vector2 origin = new(FrameWidth / 2f, FrameHeight / 2f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, frame
                , Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>消失时播放低音量电弧音效，并生成五粒沿当前速度飞散的无重力电弧尘。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item93.WithVolumeScale(0.25f), Projectile.position);
            for (int index = 0; index < 5; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.Center, 1, 1, DustID.Electric
                    , Projectile.velocity.X, Projectile.velocity.Y, 0, default, 0.5f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
    }
}
