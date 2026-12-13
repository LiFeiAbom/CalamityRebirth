using Microsoft.Xna.Framework;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克宇宙泡：召唤命中生成的八速追踪泡。</summary>
    internal sealed class XerocBubble : ModProjectile
    {
        /// <summary>设置 20×20、半透明、单次命中和 200 帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
        }
        /// <summary>生成粉色尘粒并向四百像素内最近的可见敌人平滑追踪。</summary>
        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > 4f)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 1f);
                dust.noGravity = true;
                dust.velocity *= 0f;
            }
            ProjUtil.HomeInNPC(Projectile, 400f, 8f, 20f, false);
        }
        /// <summary>NPC 命中施加 200 帧着火与诅咒狱火。</summary>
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
