using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>光噬者左键主火焰：高速无限穿透并持续施加完整外神减益组。</summary>
    internal sealed class ExoFire : ModProjectile
    {
        /// <summary>首次更新时记录速度是否需要随机加速。</summary>
        private bool producedAcceleration;
        /// <summary>使用项目内透明贴图，火焰由三种彩色尘埃混合构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用二十四像素判定、十次额外更新、五帧本地免疫和一百八十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.timeLeft = 180;
        }
        /// <summary>
        /// 首次更新施加正负百分之三速度扰动，之后生成三种颜色的外神火焰尘。
        /// </summary>
        public override void AI()
        {
            float speedX = 1f;
            float speedY = 1f;
            if (!producedAcceleration)
            {
                speedX = Main.rand.NextBool(2) ? 1.03f : 0.97f;
                Projectile.velocity *= Utils.RandomVector2(Main.rand, 0.97f, 1.03f);
                producedAcceleration = true;
            }
            Projectile.velocity.X *= speedX;
            Projectile.velocity.X *= speedY;
            if (Projectile.ai[0] > 7f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 8f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 9f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 10f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                int dustType = Main.rand.NextBool(2) ? 107 : 234;
                if (Main.rand.NextBool(4))
                    dustType = 269;
                if (Main.rand.NextBool(2))
                {
                    for (int index = 0; index < 2; index++)
                    {
                        int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                            , Projectile.position.Y), Projectile.width, Projectile.height
                            , dustType, Projectile.velocity.X * 0.2f
                            , Projectile.velocity.Y * 0.2f, 100, default, 0.6f);
                        Dust dust = Main.dust[dustIndex];
                        if (Main.rand.NextBool(3))
                        {
                            dust.scale *= 1.5f;
                            dust.velocity.X *= 1.2f;
                            dust.velocity.Y *= 1.2f;
                        }
                        else
                        {
                            dust.scale *= 0.75f;
                        }
                        dust.noGravity = true;
                        dust.velocity.X *= 0.8f;
                        dust.velocity.Y *= 0.8f;
                        dust.scale *= dustScale;
                        dust.velocity += Projectile.velocity;
                    }
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>NPC 命中施加完整外神减益组。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => ExoProjectileHelper.ApplyExoDebuffs(target);
        /// <summary>PvP 命中施加完整外神减益组。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
            => ExoProjectileHelper.ApplyExoDebuffs(target);
    }
}
