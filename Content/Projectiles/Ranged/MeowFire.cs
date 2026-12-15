using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 喵喵喷射器的蓝色火焰：无限穿透、八帧命中免疫，并在每次命中时播放蓝焰猫叫。
    /// </summary>
    internal sealed class MeowFire : ModProjectile
    {
        /// <summary>使用项目内透明贴图，火焰轮廓完全由蓝色尘埃构成。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>使用六像素判定、三次额外更新和九十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 90;
        }
        /// <summary>
        /// 前七个更新节拍只推进计数，之后每个节拍生成两粒蓝色火焰尘。
        /// </summary>
        public override void AI()
        {
            if (Projectile.ai[0] > 7f)
            {
                float dustScale = 1f;
                if (Projectile.ai[0] == 8f)
                    dustScale = 0.25f;
                else if (Projectile.ai[0] == 9f)
                    dustScale = 0.5f;
                else if (Projectile.ai[0] == 10f)
                    dustScale = 0.75f;
                Projectile.ai[0] += 1f;
                for (int index = 0; index < 2; index++)
                {
                    int dustIndex = Dust.NewDust(new Vector2(Projectile.position.X
                        , Projectile.position.Y), Projectile.width, Projectile.height, DustID.BlueFairy
                        , Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f
                        , 100, default, 1f);
                    Dust dust = Main.dust[dustIndex];
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 1.75f;
                        dust.velocity.X *= 2f;
                        dust.velocity.Y *= 2f;
                    }
                    else
                    {
                        dust.scale *= 0.5f;
                    }
                    dust.velocity.X *= 1.2f;
                    dust.velocity.Y *= 1.2f;
                    dust.scale *= dustScale;
                    dust.velocity += Projectile.velocity;
                    if (!dust.noGravity)
                        dust.velocity *= 0.5f;
                }
            }
            else
            {
                Projectile.ai[0] += 1f;
            }
            Projectile.rotation += 0.3f * Projectile.direction;
        }
        /// <summary>
        /// 命中后设置八帧玩家局部免疫，在命中位置收缩判定并播放猫叫、爆发蓝色火焰尘。
        /// </summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 8;
            SoundEngine.PlaySound(SoundID.Item57, Projectile.position);
            Projectile.position.X += Projectile.width / 2f;
            Projectile.position.Y += Projectile.height / 2f;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.position.X -= Projectile.width / 2f;
            Projectile.position.Y -= Projectile.height / 2f;
            for (int index = 0; index < 10; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.BlueFairy);
                Main.dust[dustIndex].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[dustIndex].scale = 0.5f;
                    Main.dust[dustIndex].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int index = 0; index < 20; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.BlueFairy, 0f, 0f, 100, default, 1.5f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 5f;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.BlueFairy);
                Main.dust[dustIndex].velocity *= 2f;
            }
            target.AddBuff(BuffID.Frostburn, 180);
        }
    }
}
