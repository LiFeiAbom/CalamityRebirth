using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 刃冠誓约剑发射的旋转鲜血镰刀。
    /// </summary>
    internal sealed class BloodScythe : ModProjectile
    {
        /// <summary>
        /// 配置单次穿透、持续六百帧的旋转近战弹幕。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }
        /// <summary>
        /// 根据剩余寿命逐渐提高速度，按当前速度旋转，并生成血液拖尾。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center
                , (255 - Projectile.alpha) * 0.35f / 255f
                , (255 - Projectile.alpha) * 0.05f / 255f
                , (255 - Projectile.alpha) * 0.075f / 255f);
            if (Math.Abs(Projectile.velocity.X) + Math.Abs(Projectile.velocity.Y) < 16f
                && Projectile.timeLeft < 420)
                Projectile.velocity *= 1.05f;
            Projectile.rotation += (Math.Abs(Projectile.velocity.X)
                + Math.Abs(Projectile.velocity.Y)) * 0.1f;
            if (Main.rand.NextBool(5))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.Blood, Projectile.velocity.X * 0.5f
                    , Projectile.velocity.Y * 0.5f);
            }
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
        /// <summary>以服务器同步后的旋转角绘制镰刀本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition
                , null, Projectile.GetAlpha(lightColor), Projectile.rotation
                , texture.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}
