using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克宇宙火：远程命中生成的受重力火焰。</summary>
    internal sealed class XerocFire : ModProjectile
    {
        /// <summary>设置 6×12、单次命中和 180 帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }
        /// <summary>应用重力、水平阻尼、旋转和粉色火焰尘，终端下落速度限制为十六。</summary>
        public override void AI()
        {
            if (float.IsNaN(Projectile.velocity.X))
                Projectile.velocity.X *= -0.1f;
            if (float.IsNaN(Projectile.velocity.X))
                Projectile.velocity.X *= -0.5f;
            if (float.IsNaN(Projectile.velocity.Y) && Projectile.velocity.Y > 1f)
                Projectile.velocity.Y *= -0.5f;
            Projectile.ai[0] = MathHelper.Clamp(Projectile.ai[0] + 1f, 0f, 5f);
            if (Projectile.ai[0] >= 5f)
            {
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Projectile.velocity.X > -0.01f && Projectile.velocity.X < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            Projectile.rotation += Projectile.velocity.X * 0.1f;
            SpawnFireDust();
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            Projectile.rotation = -Projectile.velocity.X * 0.05f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
        }
        /// <summary>每帧生成一枚上浮粉色尘，半数节拍追加一枚横移尘。</summary>
        private void SpawnFireDust()
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width
                , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 0.75f);
            dust.position += new Vector2(-2f, 2f);
            dust.scale += Main.rand.Next(50) * 0.01f;
            dust.noGravity = true;
            dust.velocity.Y -= 2f;
            if (!Main.rand.NextBool(2))
                return;
            Dust side = Dust.NewDustDirect(Projectile.position, Projectile.width
                , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 0.75f);
            side.position += new Vector2(-2f, 2f);
            side.scale += 0.3f + Main.rand.Next(50) * 0.01f;
            side.noGravity = true;
            side.velocity *= 0.1f;
        }
        /// <summary>碰墙不反弹也不消失，只继续受重力和阻尼影响。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.penetrate == 0)
                Projectile.Kill();
            return false;
        }
        /// <summary>NPC 命中施加 160 帧着火与诅咒狱火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 160);
            target.AddBuff(BuffID.CursedInferno, 160);
        }
        /// <summary>PvP 命中使用相同双火焰减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!info.PvP)
                return;
            target.AddBuff(BuffID.OnFire, 160);
            target.AddBuff(BuffID.CursedInferno, 160);
        }
    }
}
