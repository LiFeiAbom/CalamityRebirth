using Microsoft.Xna.Framework;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克之星：盗贼命中生成的追踪星光。</summary>
    internal sealed class XerocStar : ModProjectile
    {
        /// <summary>设置 20×20、单次命中、300 帧寿命和半透明外观。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }
        /// <summary>旋转并向四百像素内最近的可见敌人以十速平滑追踪。</summary>
        public override void AI()
        {
            Projectile.rotation += 0.25f;
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > 4f)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 2f);
                dust.noGravity = true;
                dust.velocity *= 0f;
            }
            ProjUtil.HomeInNPC(Projectile, 400f, 10f, 20f, false);
        }
        /// <summary>NPC 命中施加 200 帧着火与 200 帧诅咒狱火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 200);
            target.AddBuff(BuffID.CursedInferno, 200);
        }
        /// <summary>PvP 命中使用相同双火焰减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!info.PvP)
                return;
            target.AddBuff(BuffID.OnFire, 200);
            target.AddBuff(BuffID.CursedInferno, 200);
        }
    }
}
