using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 电击光环：三列六行共十八帧的持续电磁场，寿命二百四十帧、半径九十八像素；
    /// 最后二十帧淡出并喷发电尘，命中 NPC 时施加三百帧带电并推离中心，PvP 只施加减益。
    /// </summary>
    internal sealed class ShockTeslaAura : ModProjectile
    {
        /// <summary>范围命中半径。</summary>
        private const float Radius = 98f;
        /// <summary>总持续时间。</summary>
        private const int Lifetime = 240;
        /// <summary>图集横向帧数。</summary>
        private const int FramesX = 3;
        /// <summary>图集纵向帧数。</summary>
        private const int FramesY = 6;
        /// <summary>亮黄色电尘类型。</summary>
        private const int BrightDust = 264;
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>使用共享的特斯拉光环图集，不新增同名或空贴图资源。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Projectiles/Typeless/TeslaAura";
        /// <summary>
        /// 使用二百一十八像素绘制框、无限穿透、二百四十帧寿命并关闭物块碰撞；
        /// 单个目标使用二十帧本地命中冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 218;
            Projectile.height = 218;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；动画每四帧推进纵向一行，六行后回到第一列，
        /// 三列播放完后循环，帧索引写入本地 AI 供绘制使用。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 3)
            {
                Projectile.localAI[0]++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.localAI[0] >= FramesY)
            {
                Projectile.localAI[0] = 0;
                Projectile.localAI[1]++;
            }
            if (Projectile.localAI[1] >= FramesX)
                Projectile.localAI[1] = 0;
        }
        /// <summary>
        /// 从三列六行图集中按本地列、行索引裁剪单帧；最后二十帧按剩余寿命线性降低不透明度，
        /// 并从进度补足电尘，每帧沿九十八像素半径附近生成两倍衰减帧数的电尘。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D sprite = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle sourceRect = new(Projectile.width * (int)Projectile.localAI[1]
                , Projectile.height * (int)Projectile.localAI[0]
                , Projectile.width, Projectile.height);
            Vector2 origin = new(Projectile.width / 2f, Projectile.height / 2f);
            float opacity = 1f;
            int sparkCount = 0;
            const int fadeTime = 20;
            if (Projectile.timeLeft < fadeTime)
            {
                opacity = Projectile.timeLeft * (1f / fadeTime);
                sparkCount = fadeTime - Projectile.timeLeft;
            }
            for (int index = 0; index < sparkCount * 2; index++)
            {
                int dustType = Main.rand.NextBool() ? BrightDust : DustID.Electric;
                Vector2 dustPosition = new(Main.rand.NextFloat(-1f, 1f)
                    , Main.rand.NextFloat(-1f, 1f));
                dustPosition.Normalize();
                dustPosition *= Radius + Main.rand.NextFloat(-2f, 2f);
                int dustIndex = Dust.NewDust(Projectile.Center + dustPosition, 1, 1
                    , dustType, 0f, 0f, 0, default, 0.75f);
                Main.dust[dustIndex].noGravity = true;
            }
            Main.spriteBatch.Draw(sprite, Projectile.Center - Main.screenPosition, sourceRect
                , Color.White * opacity, Projectile.rotation, origin, 1f
                , SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>
        /// 命中 NPC 时施加三百帧带电；对具有击退抗性的合法目标，
        /// 按光环到目标的单位方向施加“基础击退减去抗性损失”的径向推力，负数截为零。
        /// </summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 300);
            if (target.knockBackResist <= 0f || !CalamityCompatUtil.ShouldAffectNPC(target))
                return;
            float knockbackMultiplier = Projectile.knockBack - (1f - target.knockBackResist);
            if (knockbackMultiplier < 0f)
                knockbackMultiplier = 0f;
            Vector2 trueKnockback = target.Center - Projectile.Center;
            trueKnockback.Normalize();
            target.velocity = trueKnockback * knockbackMultiplier;
        }
        /// <summary>PvP 命中只施加三百帧带电，不覆盖玩家速度。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 300);
        }
        /// <summary>取中心到目标矩形四角的最短距离，小于等于九十八像素时命中。</summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float distance1 = Vector2.Distance(Projectile.Center, targetHitbox.TopLeft());
            float distance2 = Vector2.Distance(Projectile.Center, targetHitbox.TopRight());
            float distance3 = Vector2.Distance(Projectile.Center, targetHitbox.BottomLeft());
            float distance4 = Vector2.Distance(Projectile.Center, targetHitbox.BottomRight());
            float minimumDistance = distance1;
            if (distance2 < minimumDistance)
                minimumDistance = distance2;
            if (distance3 < minimumDistance)
                minimumDistance = distance3;
            if (distance4 < minimumDistance)
                minimumDistance = distance4;
            return minimumDistance <= Radius;
        }
    }
}
