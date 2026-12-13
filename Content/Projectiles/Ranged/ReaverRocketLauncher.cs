using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>掠夺者火箭发射标记：在 20 帧内依次生成三枚不同方向的追踪火箭。</summary>
    internal sealed class ReaverRocketLauncher : ModProjectile
    {
        /// <summary>复用迷你火箭贴图并保持隐形标记判定。</summary>
        public override string Texture =>
            "CalamityRebirth/Content/Projectiles/Ranged/ReaverMiniRocket";
        /// <summary>设置 20 帧寿命和透明的一击标记。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 20;
            Projectile.netImportant = true;
        }
        /// <summary>按 20、10、1 帧三个时间点生成直射与左右偏转 140° 的火箭。</summary>
        public override void AI()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Player owner = Main.player[Projectile.owner];
            Vector2 armPosition = owner.RotatedRelativePoint(owner.MountedCenter, true);
            Vector2 verticalOffset = Vector2.UnitY.RotatedBy(Projectile.rotation);
            Vector2 spawnPosition = armPosition + Projectile.velocity * 55f - verticalOffset * 10f;
            Vector2 velocity = Projectile.velocity * 500f;
            if (Projectile.timeLeft == 20)
                SpawnRocket(spawnPosition, velocity);
            if (Projectile.timeLeft == 10)
                SpawnRocket(spawnPosition, velocity.RotatedBy(MathHelper.ToRadians(-140f)));
            if (Projectile.timeLeft == 1)
                SpawnRocket(spawnPosition, velocity.RotatedBy(MathHelper.ToRadians(140f)));
        }
        /// <summary>以标记伤害的 70% 生成一枚迷你火箭。</summary>
        private void SpawnRocket(Vector2 position, Vector2 velocity)
        {
            int damage = (int)(Projectile.damage * 0.70f);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, velocity
                , ModContent.ProjectileType<ReaverMiniRocket>(), damage, 2f, Projectile.owner);
        }
    }
}
