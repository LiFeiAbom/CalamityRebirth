using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 电击手雷范围爆炸：十帧寿命、一百像素半径，首两帧喷发蓝色与亮黄色电尘；
    /// 命中 NPC 或 PvP 玩家时施加三百帧带电。
    /// </summary>
    internal sealed class ShockGrenadeExplosion : ModProjectile
    {
        /// <summary>范围命中半径。</summary>
        private const float Radius = 100f;
        /// <summary>亮黄色电尘类型。</summary>
        private const int BrightDust = 264;
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>复用工程现有的单像素空贴图，不新增空资源文件。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>
        /// 使用三百二十像素命中框承载自定义范围、无限穿透、十帧寿命并关闭物块碰撞；
        /// 单个目标只结算一次命中。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 320;
            Projectile.height = 320;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>首帧写入盗贼类型标记；剩余寿命不少于八帧时每帧生成五十粒八速度电尘。</summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Projectile.timeLeft < 8)
                return;
            for (int index = 0; index < 50; index++)
            {
                int dustType = Main.rand.NextBool() ? BrightDust : DustID.Electric;
                Vector2 dustVelocity = new(Main.rand.NextFloat(-1f, 1f)
                    , Main.rand.NextFloat(-1f, 1f));
                dustVelocity.Normalize();
                dustVelocity *= 8f;
                int dustIndex = Dust.NewDust(Projectile.Center, 1, 1, dustType
                    , dustVelocity.X, dustVelocity.Y, 0, default, 0.75f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
        /// <summary>命中 NPC 时施加三百帧带电。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 300);
        }
        /// <summary>PvP 命中同样施加三百帧带电。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 300);
        }
        /// <summary>取中心到目标矩形四角的最短距离，小于等于一百像素时命中。</summary>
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
