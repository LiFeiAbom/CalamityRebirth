using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 超新星追踪能量：八像素判定、一次穿透、不撞物块；
    /// 前八十九个更新节拍逐帧减速且不可伤害，第九十拍起开启额外更新并追踪首个合法目标。
    /// </summary>
    internal sealed class SupernovaHoming : ModProjectile
    {
        /// <summary>开始追踪与允许伤害的更新节拍。</summary>
        private const int HomingDelay = 90;
        /// <summary>追踪搜索的基础半径。</summary>
        private const float HomingRange = 500f;
        /// <summary>追踪目标方向的期望速度。</summary>
        private const float HomingSpeed = 12f;
        /// <summary>旧速度保留权重。</summary>
        private const float HomingInertia = 20f;
        /// <summary>确保外部盗贼全局弹幕标记只在首个 AI 帧写入一次。</summary>
        private bool rogueMarked;
        /// <summary>复用工程的单像素空贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用八像素判定、一次穿透、关闭物块碰撞与盗贼伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；前八十九个节拍把速度每帧乘零点九八，
        /// 第九十拍起开启一次额外更新，并在五百像素加目标半宽高的范围内寻找首个
        /// 有中心碰撞视线的合法 NPC。找到目标后按二十权重向十二速度插值，找不到则销毁。
        /// 偶数节拍生成一粒彩虹尘并跟随一半弹幕速度，所有节拍均按每帧零点二五弧度旋转。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            int dustType = ProjUtil.GetSupernovaDustType();
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] % 2f == 0f)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width - 28
                    , Projectile.height - 28, dustType, 0f, 0f, 100, default, 1.5f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 0.1f;
                Main.dust[dustIndex].velocity += Projectile.velocity * 0.5f;
            }
            if (Projectile.ai[0] < HomingDelay)
            {
                Projectile.velocity *= 0.98f;
            }
            else
            {
                Projectile.extraUpdates = 1;
                Vector2 targetCenter = Projectile.Center;
                bool foundTarget = false;
                for (int index = 0; index < Main.maxNPCs; index++)
                {
                    NPC npc = Main.npc[index];
                    if (!npc.CanBeChasedBy(Projectile, false))
                        continue;
                    float extraDistance = npc.width / 2f + npc.height / 2f;
                    if (Vector2.Distance(npc.Center, Projectile.Center)
                            >= HomingRange + extraDistance
                        || !Collision.CanHit(Projectile.Center, 1, 1
                            , npc.Center, 1, 1))
                        continue;
                    targetCenter = npc.Center;
                    foundTarget = true;
                    break;
                }
                if (!foundTarget)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 homingDirection = Projectile.DirectionTo(targetCenter);
                if (homingDirection.HasNaNs())
                    homingDirection = Vector2.UnitY;
                Projectile.velocity = (Projectile.velocity * HomingInertia
                    + homingDirection * HomingSpeed) / (HomingInertia + 1f);
            }
            Projectile.rotation += 0.25f;
        }
        /// <summary>追踪开始前不可命中，第九十拍起恢复默认命中规则。</summary>
        public override bool? CanDamage()
            => Projectile.ai[0] >= HomingDelay ? null : false;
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
        /// <summary>
        /// 消失时把判定框原地扩为二十四像素，并沿当前速度方向绘制三十六粒骨火色椭圆爆发尘。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.position -= Projectile.Size * 0.5f;
            const int ringDust = 36;
            for (int index = 0; index < ringDust; index++)
            {
                Vector2 ringOffset = Vector2.Normalize(Projectile.velocity)
                    * new Vector2(Projectile.width / 2f, Projectile.height) * 0.75f;
                ringOffset = ringOffset.RotatedBy((index - (ringDust / 2 - 1))
                    * 6.28318548f / ringDust) + Projectile.Center;
                Vector2 radialOffset = ringOffset - Projectile.Center;
                int dustIndex = Dust.NewDust(ringOffset + radialOffset, 0, 0
                    , DustID.BoneTorch, radialOffset.X * 0.5f, radialOffset.Y * 0.5f
                    , 100, default, 0.75f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
    }
}
