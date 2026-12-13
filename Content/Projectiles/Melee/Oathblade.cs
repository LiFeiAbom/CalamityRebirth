using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 破灭魔王剑发射的誓言镰刀，沿用恶魔镰刀的原版飞行模板。
    /// </summary>
    internal sealed class Oathblade : ModProjectile
    {
        /// <summary>注册十格速度残影。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }
        /// <summary>配置半透明、单次穿透的近战镰刀。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = ProjAIStyleID.Sickle;
            AIType = ProjectileID.DemonScythe;
            Projectile.alpha = 100;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }
        /// <summary>提供紫色照明并按飞行路径生成暗影拖尾。</summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.35f, 0f, 0.35f);
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.ShadowbeamStaff, Projectile.velocity.X * 0.25f
                    , Projectile.velocity.Y * 0.25f);
            }
        }
        /// <summary>命中 NPC 时附加着火与暗影焰。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.ShadowFlame, 90);
        }
        /// <summary>PvP 使用本工程暗影焰，保证玩家目标实际承受持续伤害。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
            ShadowflameII.ApplyToPlayer(target, 90);
        }
        /// <summary>绘制十格残影拖尾。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type]
                , lightColor, 2);
            return false;
        }
    }
}
