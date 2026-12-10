using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 1.3 版射水鱼水柱：以八乘八隐形弹幕承载硫海水尘、二次穿透和潮湿减益。
    /// 弹幕前五个更新节拍不生成粒子，之后逐帧形成六段连续水迹，消散时爆发一百枚水尘。
    /// </summary>
    internal sealed class ArcherfishShot : ModProjectile
    {
        /// <summary>缓存当前灾厄分支的硫海水尘注册类型；零表示未找到并回退普通水尘。</summary>
        private static int sulfurousSeaAcidDustType = -1;
        /// <summary>复用工程内透明贴图，实际轮廓完全由水尘构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用八乘八判定、二次穿透、六百帧寿命和两次额外更新。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = 2;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 2;
        }
        /// <summary>前五帧保持纯净，之后每帧生成六段延迟水迹，并概率追加一枚偏移水尘。</summary>
        public override void AI()
        {
            if (Projectile.localAI[0] < 5f)
            {
                Projectile.localAI[0] += 1f;
                return;
            }
            int customDust = GetSulfurousSeaAcidDustType();
            for (int i = 0; i < 6; i++)
            {
                float trailX = Projectile.velocity.X / 6f * i;
                float trailY = Projectile.velocity.Y / 6f * i;
                int index = Dust.NewDust(new Vector2(Projectile.position.X + 6f
                    , Projectile.position.Y + 6f), Projectile.width - 12
                    , Projectile.height - 12, DustID.Water, 0f, 0f, customDust
                    , default, 1.2f);
                Dust dust = Main.dust[index];
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                dust.noGravity = true;
                dust.velocity *= 0.3f;
                dust.velocity += Projectile.velocity * 0.5f;
                dust.position = Projectile.Center - new Vector2(trailX, trailY);
                dust.velocity *= 0.2f;
            }
            if (!Main.rand.NextBool(4))
                return;
            int extraIndex = Dust.NewDust(new Vector2(Projectile.position.X + 6f
                , Projectile.position.Y + 6f), Projectile.width - 12
                , Projectile.height - 12, DustID.Water, 0f, 0f, customDust
                , default, 0.65f);
            Dust extra = Main.dust[extraIndex];
            extra.velocity *= 0.5f;
            extra.velocity += Projectile.velocity * 0.5f;
        }
        /// <summary>消散时保留百分之二十旧速度，并沿该方向爆发一百枚带随机偏转的水尘。</summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.velocity = Projectile.oldVelocity * 0.2f;
            int customDust = GetSulfurousSeaAcidDustType();
            for (int i = 0; i < 100; i++)
            {
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Water, 0f, 0f, customDust
                    , default, 1.2f);
                Dust dust = Main.dust[index];
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
                if (Main.rand.NextBool(2))
                    dust.scale = 0.6f;
                else
                    dust.noGravity = true;
                dust.velocity *= 0.3f;
                dust.velocity += Projectile.velocity;
                dust.velocity *= 1f + Main.rand.Next(-100, 101) * 0.01f;
                dust.velocity.X += Main.rand.Next(-50, 51) * 0.015f;
                dust.velocity.Y += Main.rand.Next(-50, 51) * 0.015f;
                dust.position = Projectile.Center;
            }
        }
        /// <summary>NPC 命中施加二百四十帧原版潮湿；1.3 版本不追加涌潮减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Wet, 240);
        }
        /// <summary>依次查找三个当前灾厄分支中的硫海水尘；不存在时回退为普通水尘。</summary>
        private static int GetSulfurousSeaAcidDustType()
        {
            if (sulfurousSeaAcidDustType >= 0)
                return sulfurousSeaAcidDustType;
            sulfurousSeaAcidDustType = 0;
            foreach (string modName in new[] { "CalamityMod"
                , "CalamityModClassicPreTrailer", "CalRD" })
            {
                if (!ModContent.TryFind<ModDust>(modName, "SulfurousSeaAcid"
                    , out ModDust dust))
                    continue;
                sulfurousSeaAcidDustType = dust.Type;
                break;
            }
            return sulfurousSeaAcidDustType;
        }
    }
}
