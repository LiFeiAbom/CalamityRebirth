using Microsoft.Xna.Framework;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克法球：魔法命中生成的七速追踪法球。</summary>
    internal sealed class XerocOrb : ModProjectile
    {
        /// <summary>设置 4×4、单次命中、200 帧寿命和不撞墙追踪。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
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
            ProjUtil.HomeInNPC(Projectile, 400f, 7f, 20f, false);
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
