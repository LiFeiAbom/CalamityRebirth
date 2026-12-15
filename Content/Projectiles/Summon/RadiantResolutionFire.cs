using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>荣耀光环发射的无贴图追踪火焰。</summary>
    internal sealed class RadiantResolutionFire : ModProjectile
    {
        /// <summary>复用工程通用隐形贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>登记为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置追踪火焰的基础尺寸和寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 300;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
        }
        /// <summary>持续生成圣焰尘并向一千七百五十像素内目标平滑追踪。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare);
            dust.velocity = Main.rand.NextVector2Unit();
            dust.noGravity = true;
            if (!ProjUtil.TryFindMinionTarget(Projectile, player, 1750f, false
                , out Vector2 target, out _))
                return;
            Projectile.velocity = (Projectile.velocity * 19f
                + Projectile.DirectionTo(target) * 20f) / 20f;
        }
        /// <summary>消失时扩展至六十像素，并按三分之一显示伤害结算爆炸。</summary>
        public override void OnKill(int timeLeft)
        {
            ProjUtil.ExpandHitboxBy(Projectile, 60);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 3;
            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare);
                dust.velocity = Main.rand.NextVector2Unit()
                    * Main.rand.NextFloat(2f, 6f);
                dust.noGravity = true;
            }
        }
    }
}
