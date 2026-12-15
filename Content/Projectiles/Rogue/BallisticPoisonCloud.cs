using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>毒弹爆炸生成的持久毒云：循环播放四帧，最后六帧逐步消散。</summary>
    internal sealed class BallisticPoisonCloud : ModProjectile
    {
        /// <summary>配置十帧纵向毒云动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 10;
        }
        /// <summary>使用三十二像素判定、无限穿透、三千六百帧寿命与四十帧本地命中冷却。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 3600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 40;
        }
        /// <summary>
        /// 前二百一十九帧循环播放前四帧，之后完整播放十帧消散并在所属客户端销毁；速度逐帧衰减并淡入。
        /// </summary>
        public override void AI()
        {
            Projectile.ai[0] += 1f;
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.ai[0] < 219f)
            {
                if (Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            else if (Projectile.owner == Main.myPlayer
                && Projectile.frame >= Main.projFrames[Type])
            {
                Projectile.Kill();
            }
            Projectile.velocity *= 0.98f;
            if (Projectile.alpha > 80)
            {
                Projectile.alpha -= 30;
                if (Projectile.alpha < 80)
                    Projectile.alpha = 80;
            }
            if (System.Math.Abs(Projectile.velocity.X) > 0.1f)
                Projectile.spriteDirection = -Projectile.direction;
        }
        /// <summary>命中 NPC 施加二百四十帧毒液。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => target.AddBuff(BuffID.Venom, 240);
        /// <summary>PvP 命中施加二百四十帧毒液。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
            => target.AddBuff(BuffID.Venom, 240);
    }
}
