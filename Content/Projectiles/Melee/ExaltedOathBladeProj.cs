using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Content.Items.Weapons.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 崇高誓言之刃发射的高速旋转飞刃。
    /// </summary>
    internal sealed class ExaltedOathBladeProj : ModProjectile
    {
        /// <summary>常态透明度。</summary>
        private const int NormalAlpha = 100;
        /// <summary>寿命末段的减速淡出帧数。</summary>
        private const int FadeOutTime = 85;
        /// <summary>武器三倍弹速对应的最大飞行速度。</summary>
        private const float MaxVelocity = ExaltedOathblade.ShootSpeed * 4f;
        /// <summary>加速阶段与淡出阶段的总寿命。</summary>
        private const int Lifetime = 435 + FadeOutTime;
        /// <summary>注册十格残影缓存并使用速度相关轨迹。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }
        /// <summary>
        /// 配置三穿透、双倍额外更新的近战飞刃，并启用每个目标独立四十帧命中冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 46;
            Projectile.alpha = NormalAlpha;
            Projectile.timeLeft = Lifetime;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.MaxUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20 * Projectile.MaxUpdates;
        }
        /// <summary>
        /// 前段持续加速至最大速度，末段减速淡出，同时按飞行方向旋转。
        /// </summary>
        public override void AI()
        {
            float alphaLightScale = Projectile.alpha / (float)NormalAlpha;
            Lighting.AddLight(Projectile.Center, 0.5f * alphaLightScale, 0f
                , 0.5f * alphaLightScale);
            if (Projectile.timeLeft > FadeOutTime)
            {
                if (Projectile.velocity.Length() < MaxVelocity)
                    Projectile.velocity *= 1.03f;
            }
            else
            {
                Projectile.velocity *= 0.95f;
            }
            if (Projectile.velocity.X < 0f)
                Projectile.spriteDirection = -1;
            else if (Projectile.velocity.X > 0f)
                Projectile.spriteDirection = 1;
            Projectile.rotation += Projectile.direction * 0.025f;
            if (Projectile.timeLeft > FadeOutTime)
            {
                Projectile.rotation += Projectile.direction * 0.25f;
            }
            else
            {
                Projectile.rotation += Projectile.direction * 0.25f
                    * (Projectile.timeLeft / (float)FadeOutTime);
            }
        }
        /// <summary>命中 NPC 时附加着火与暗影焰。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.ShadowFlame, 90);
        }
        /// <summary>PvP 使用可被玩家正确结算的本工程暗影焰，其余减益与 NPC 相同。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
            ShadowflameII.ApplyToPlayer(target, 90);
        }
        /// <summary>绘制十格速度残影。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type]
                , lightColor, 2);
            return false;
        }
        /// <summary>末段同时降低亮度和透明度，防止淡出阶段仍保持刺眼高光。</summary>
        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.timeLeft < FadeOutTime)
            {
                byte brightness = (byte)(Projectile.timeLeft * 3);
                byte alpha = (byte)(NormalAlpha * (brightness / (float)byte.MaxValue));
                Projectile.alpha = alpha;
                return new Color(brightness, brightness, brightness, Projectile.alpha);
            }
            Projectile.alpha = NormalAlpha;
            return new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, Projectile.alpha);
        }
    }
}
