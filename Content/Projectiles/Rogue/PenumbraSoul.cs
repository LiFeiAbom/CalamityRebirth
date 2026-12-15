using CalamityRebirth.Content.Items.Weapons.Rogue;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 半影灵魂：十八像素判定、两次穿透、一百五十帧寿命与双倍更新频率；
    /// 持续拖出暗影尘并在四百像素内追踪首个合法目标，命中后急停、停止追踪、变暗并爆裂尘雾。
    /// </summary>
    internal sealed class PenumbraSoul : ModProjectile
    {
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>注册六格历史位置缓存与零号拖尾模式。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        /// <summary>
        /// 使用十八像素判定、两次穿透、一百五十帧寿命、双倍更新频率与十帧本地 NPC 受击冷却；
        /// 关闭物块碰撞、忽略水阻并从八十透明度开始绘制。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.height = 18;
            Projectile.width = 18;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
            Projectile.timeLeft = 150;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 80;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；按速度方向旋转并调整绘制偏移，每帧生成一粒带速度余量的暗影尘；
        /// 递减首 AI 冷却，次 AI 为零时以三十五惯性权重、四百像素范围追踪目标。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            DrawOffsetX = 1;
            DrawOriginOffsetY = 4;
            int dustIndex = Dust.NewDust(Projectile.position - Projectile.velocity
                , Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 0
                , new Color(38, 30, 43));
            Main.dust[dustIndex].noGravity = true;
            Main.dust[dustIndex].velocity += Projectile.velocity * 0.8f;
            if (Projectile.ai[0] > 0f)
                Projectile.ai[0] -= 1f;
            if (Projectile.ai[1] == 0f)
            {
                ProjUtil.HomeInNPCFirstTarget(Projectile, false, 400f
                    , Penumbra.ShootSpeed * 1.5f, 35f);
            }
        }
        /// <summary>按全部历史位置绘制中心化残影与本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAllAfterimagesCentered(Projectile, lightColor);
            return false;
        }
        /// <summary>
        /// 命中 NPC 时把速度乘以零点四、关闭后续追踪、透明度增加二十并封顶二百五十五；
        /// 随后生成六至十粒速度一至三、缩放一至一点八的无重力暗影尘。
        /// </summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity *= 0.4f;
            Projectile.ai[1] = 1f;
            Projectile.alpha += 20;
            if (Projectile.alpha > 255)
                Projectile.alpha = 255;
            int dustCount = Main.rand.Next(6, 11);
            for (int index = 0; index < dustCount; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Shadowflame, 0f, 0f, 0
                    , new Color(38, 30, 43));
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= Main.rand.NextFloat(1.4f, 2.6f);
                Main.dust[dustIndex].scale = Main.rand.NextFloat(1.0f, 1.8f);
            }
        }
        /// <summary>消失时生成三十至四十粒速度二至三点一、缩放一至一点八的暗影尘。</summary>
        public override void OnKill(int timeLeft)
        {
            int dustCount = Main.rand.Next(30, 41);
            for (int index = 0; index < dustCount; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Shadowflame, 0f, 0f, 0
                    , new Color(38, 30, 43));
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= Main.rand.NextFloat(2.0f, 3.1f);
                Main.dust[dustIndex].scale = Main.rand.NextFloat(1.0f, 1.8f);
            }
        }
    }
}
