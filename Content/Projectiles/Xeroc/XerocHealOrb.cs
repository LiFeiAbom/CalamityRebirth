using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Xeroc
{
    /// <summary>克希洛克治疗球：追踪附近伤势最重的友方玩家并结算一次治疗。</summary>
    internal sealed class XerocHealOrb : ModProjectile
    {
        /// <summary>设置 4×4 判定、240 帧寿命和三次额外更新。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 3;
        }
        /// <summary>以五点五速度平滑追踪 ai[0] 指定玩家，接触时由本地拥有者提交治疗。</summary>
        public override void AI()
        {
            int targetIndex = (int)Projectile.ai[0];
            if (!Main.player.IndexInRange(targetIndex) || !Main.player[targetIndex].active
                || Main.player[targetIndex].dead)
            {
                Projectile.Kill();
                return;
            }
            Player target = Main.player[targetIndex];
            float distance = Vector2.Distance(target.Center, Projectile.Center);
            if (distance < 50f && Projectile.Hitbox.Intersects(target.Hitbox))
            {
                int heal = (int)Projectile.ai[1];
                if (Projectile.owner == Main.myPlayer
                    && !Main.player[Main.myPlayer].moonLeech && heal > 0)
                {
                    target.HealEffect(heal, false);
                    target.Heal(heal);
                    NetMessage.SendData(MessageID.SpiritHeal, -1, -1, null
                        , targetIndex, heal);
                }
                Projectile.Kill();
                return;
            }
            Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            Projectile.velocity = (Projectile.velocity * 15f + desired * 5.5f) / 16f;
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width
                , Projectile.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 1f);
            dust.noGravity = true;
            dust.velocity *= 0f;
            dust.position -= Projectile.velocity * 0.2f;
        }
    }
}
