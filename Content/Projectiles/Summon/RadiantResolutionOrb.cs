using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>荣耀光环生成的大型追踪太阳。</summary>
    internal sealed class RadiantResolutionOrb : ModProjectile
    {
        /// <summary>注册六帧动画和召唤攻击标记。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置高生命、本地命中间隔和单次穿透。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 64;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        /// <summary>淡入并循环六帧动画，前三十帧加速后开始追踪目标。</summary>
        public override void AI()
        {
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 9);
            ProjUtil.AnimateProjectile(Projectile, 6, 8);
            if (Projectile.ai[0]++ < 30f)
            {
                Projectile.velocity *= 1.01f;
                return;
            }
            Player player = Main.player[Projectile.owner];
            if (!ProjUtil.TryFindMinionTarget(Projectile, player, 2000f, false
                , out Vector2 target, out _))
                return;
            Projectile.velocity = (Projectile.velocity * 7f
                + Projectile.DirectionTo(target) * 19f) / 8f;
        }
    }
}
