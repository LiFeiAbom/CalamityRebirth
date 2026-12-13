using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克爆炸：近战命中生成的高密度粉色爆炸尘。</summary>
    internal sealed class XerocBlast : ModProjectile
    {
        /// <summary>设置 20×20、无碰撞、单次命中和五帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 5;
        }
        /// <summary>提供紫色照明并每帧向四周喷射十四枚粉色爆炸尘。</summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.35f / 255f
                , (255 - Projectile.alpha) * 0.05f / 255f
                , (255 - Projectile.alpha) * 0.25f / 255f);
            Projectile.ai[0] += 4f;
            for (int i = 0; i < 14; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(10f, 10f);
                if (velocity == Vector2.Zero)
                    velocity = Vector2.UnitY;
                velocity = velocity.SafeNormalize(Vector2.UnitY)
                    * Main.rand.NextFloat(3f, 9f);
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 1f);
                dust.noGravity = true;
                dust.position = Projectile.Center + Main.rand.NextVector2Circular(10f, 10f);
                dust.velocity = velocity;
            }
        }
        /// <summary>NPC 命中施加 120 帧着火与诅咒狱火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.CursedInferno, 120);
            target.AddBuff(BuffID.OnFire, 120);
        }
        /// <summary>PvP 命中使用相同双火焰减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!info.PvP)
                return;
            target.AddBuff(BuffID.CursedInferno, 120);
            target.AddBuff(BuffID.OnFire, 120);
        }
    }
}
