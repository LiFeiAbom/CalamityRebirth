using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// Classic 1.2 等离子爆炸弹：二十六乘二十六判定、一次穿透、六百帧寿命和轨迹残影。
    /// 弹体死亡时生成四百乘四百等离子爆炸，并在飞行过程中持续释放蓝焰尘和短促音效。
    /// </summary>
    internal sealed class PlasmaBlast : ModProjectile
    {
        /// <summary>配置高速穿透爆炸弹。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.alpha = 150;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            AIType = ProjectileID.StarWrath;
        }
        /// <summary>
        /// 在地面高度以下启用地形碰撞，按短随机间隔播放星弹音效，
        /// 并逐帧提高透明度、旋转和蓝焰拖尾。
        /// </summary>
        public override void AI()
        {
            if (Projectile.Center.Y > Projectile.ai[1])
                Projectile.tileCollide = true;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 20 + Main.rand.Next(40);
                SoundEngine.PlaySound(SoundID.Item9, Projectile.position);
            }
            Projectile.alpha -= 15;
            int minimumAlpha = Projectile.Center.Y >= Projectile.ai[1] ? 0 : 150;
            if (Projectile.alpha < minimumAlpha)
                Projectile.alpha = minimumAlpha;
            Projectile.localAI[0] += (Math.Abs(Projectile.velocity.X)
                + Math.Abs(Projectile.velocity.Y)) * 0.01f * Projectile.direction;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Main.rand.NextBool(16))
            {
                Vector2 sideways = Vector2.UnitX.RotatedByRandom(MathHelper.PiOver2)
                    .RotatedBy(Projectile.velocity.ToRotation());
                int index = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.FireworkFountain_Blue
                    , Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f
                    , 150, default, 1.2f);
                Main.dust[index].velocity = sideways * 0.66f;
                Main.dust[index].position = Projectile.Center + sideways * 12f;
            }
            if (Main.rand.NextBool(48))
            {
                int index = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center
                    , new Vector2(Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f)
                    , 16, 1f);
                Main.gore[index].velocity *= 0.66f;
                Main.gore[index].velocity += Projectile.velocity * 0.3f;
            }
            if (Projectile.ai[1] == 1f)
            {
                Projectile.light = 0.9f;
                if (Main.rand.NextBool(10))
                {
                    Dust.NewDust(Projectile.position, Projectile.width
                        , Projectile.height, DustID.FireworkFountain_Blue
                        , Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f
                        , 150, default, 1.2f);
                }
                if (Main.rand.NextBool(20))
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position
                        , new Vector2(Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f)
                        , Main.rand.Next(16, 18), 1f);
                    return;
                }
            }
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.1f / 255f
                , (255 - Projectile.alpha) * 0.7f / 255f
                , (255 - Projectile.alpha) * 0.15f / 255f);
        }
        /// <summary>弹体消亡时由拥有者生成等离子爆炸，并播放爆炸音效与五枚尾焰尘。</summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Vector2.Zero, ModContent.ProjectileType<PlasmaExplosion>()
                    , Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.FireworkFountain_Blue
                    , Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
        }
    }
}
