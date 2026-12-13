using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 旧主誓约剑发射的追踪火焰。
    /// </summary>
    internal sealed class OathswordFlame : ModProjectile
    {
        /// <summary>
        /// 火焰初始完全透明，并在后续更新中逐渐显现。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 240;
            Projectile.Opacity = 0f;
        }
        /// <summary>
        /// 约十三帧完成淡入，并在七百像素范围内追踪有视线的敌人。
        /// </summary>
        public override void AI()
        {
            Projectile.Opacity = MathHelper.Clamp(Projectile.Opacity + 0.08f, 0f, 1f);
            ProjUtil.HomeInNPC(Projectile, 700f, 15f, 10f, false);
        }
        /// <summary>命中 NPC 时附加三秒着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
        /// <summary>命中 PvP 玩家时附加三秒着火。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
        /// <summary>消失时播放爆炸声并迸发粉红火光。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.Resize(100, 100);
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.PinkFairy, Projectile.oldVelocity.X * 2.5f
                    , Projectile.oldVelocity.Y * 2.5f);
            }
        }
        /// <summary>由弹幕透明度生成渐显的浅灰色着色。</summary>
        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(200, 200, 200, (byte)(Projectile.Opacity * 255f));
        }
    }
}
