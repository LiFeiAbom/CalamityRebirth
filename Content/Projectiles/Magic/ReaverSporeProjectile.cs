using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>
    /// 掠夺者孢子气团公共基类，保留三套绿色孢子贴图、缓慢减速、淡出与残影绘制。
    /// 法师与召唤版本只在伤害类型上不同。
    /// </summary>
    internal abstract class ReaverSporeProjectile : ModProjectile
    {
        /// <summary>由具体子类返回对应的魔法或召唤伤害类型。</summary>
        protected abstract DamageClass SporeDamageClass { get; }
        /// <summary>启用两帧残影缓存。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        /// <summary>设置 32×32 气团、无限穿透、虾蛄气团 AI 与对应伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.aiStyle = 569;
            Projectile.DamageType = SporeDamageClass;
            TryMarkDefenseDamage();
        }
        /// <summary>气团存在 60 帧后逐渐透明，并在透明度到达上限时消失。</summary>
        public override void AI()
        {
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] > 60f)
                Projectile.localAI[0] += 10f;
            if (Projectile.localAI[0] > 255f)
            {
                Projectile.localAI[0] = 255f;
                Projectile.Kill();
            }
            float light = (255 - Projectile.alpha) * 0.6f / 255f;
            Lighting.AddLight(Projectile.Center, 0f, light, 0f);
            Projectile.alpha = (int)(100f + Projectile.localAI[0]);
            Projectile.rotation += Projectile.velocity.X * 0.02f;
            Projectile.rotation += Projectile.direction * 0.002f;
            Projectile.velocity *= 0.96f;
        }
        /// <summary>绘制两帧残影后跳过默认本体，保持原气团视觉密度。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type]
                , lightColor, 1);
            return false;
        }
        /// <summary>PvP 命中时与孢子爆发一致地施加两秒中毒。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (info.PvP)
                target.AddBuff(BuffID.Poisoned, 120);
        }
        /// <summary>仅在现代灾厄存在时把气团标记为可破坏玩家防御的弹幕。</summary>
        private void TryMarkDefenseDamage()
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                calamity.Call("SetDefenseDamageProjectile", Projectile, true);
        }
    }
}
