using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>光噬者右键主弹：追踪并粘附敌人，同时生成五枚环绕光弹。</summary>
    internal sealed class ExoLightBurst : ModProjectile
    {
        /// <summary>复用项目内已有透明贴图，不创建新的空贴图资源。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>开始追踪目标的最小距离。</summary>
        private const float MinDistanceFromTarget = 45f;
        /// <summary>最大索敌距离。</summary>
        private const float MaxDistanceFromTarget = 1350f;
        /// <summary>允许弹幕拥有唯一网络标识，供环绕光弹引用。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NeedsUUID[Type] = true;
        }
        /// <summary>使用一百九十像素巨型判定、五次本地命中冷却和一百八十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 190;
            Projectile.height = 190;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.timeLeft = 180;
        }
        /// <summary>
        /// 首次更新在非服务器端生成五枚环绕光弹，之后以每帧零点一弧度转向最近目标并执行粘附追随。
        /// </summary>
        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int index = 0; index < 5; index++)
                    {
                        Projectile orbit = Projectile.NewProjectileDirect(
                            Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                            , ModContent.ProjectileType<ExoLight>(), Projectile.damage
                            , Projectile.knockBack, Projectile.owner);
                        orbit.localAI[1] = Projectile.GetByUUID(Projectile.owner
                            , Projectile.whoAmI);
                    }
                }
                Projectile.localAI[1] = 1f;
            }
            if (Projectile.ai[0] == 0f)
            {
                NPC target = ExoProjectileHelper.FindClosestTarget(Projectile.Center
                    , MaxDistanceFromTarget, true, true);
                if (target is not null
                    && Projectile.Distance(target.Center) > MinDistanceFromTarget)
                {
                    float angleOffset = Projectile.AngleTo(target.Center)
                        - Projectile.velocity.ToRotation();
                    angleOffset = MathHelper.WrapAngle(angleOffset);
                    Projectile.velocity = Projectile.velocity.RotatedBy(
                        MathHelper.Clamp(angleOffset, -0.1f, 0.1f));
                }
            }
            ExoProjectileHelper.StickyProjAI(Projectile, 5);
        }
        /// <summary>命中时调用旧版粘连选择逻辑，每个目标最多允许四枚附着弹幕。</summary>
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
            => ExoProjectileHelper.ModifyHitNPCSticky(Projectile, 4);
        /// <summary>完成粘连后停止继续伤害。</summary>
        public override bool? CanDamage()
            => Projectile.ai[0] == 1f ? false : base.CanDamage();
        /// <summary>按目标尺寸扩展碰撞矩形，最大限制为一百五十像素。</summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int width = (int)MathHelper.Min(targetHitbox.Width, 150);
            int height = (int)MathHelper.Min(targetHitbox.Height, 150);
            ExoProjectileHelper.ExpandHitbox(Projectile, width, height);
            return null;
        }
        /// <summary>NPC 命中施加双倍时长的外神减益组。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => ExoProjectileHelper.ApplyExoDebuffs(target, 2f);
        /// <summary>PvP 命中施加双倍时长的外神减益组。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
            => ExoProjectileHelper.ApplyExoDebuffs(target, 2f);
    }
}
