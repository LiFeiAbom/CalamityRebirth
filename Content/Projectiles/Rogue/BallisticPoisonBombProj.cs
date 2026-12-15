using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>弹道毒弹主弹：粘附方块并受重力影响，命中或超时后范围爆炸。</summary>
    internal sealed class BallisticPoisonBombProj : ModProjectile
    {
        /// <summary>使用二十四像素判定、无限穿透和二百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 生成毒尘、粘附实心方块并施加重力；最后三帧由所属客户端提前扩展到一百二十八像素爆炸范围。
        /// </summary>
        public override void AI()
        {
            if (Main.rand.NextBool(6))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.Demonite, Projectile.velocity.X * 0.5f
                    , Projectile.velocity.Y * 0.5f);
            }
            ProjUtil.StickToTiles(Projectile, true, false);
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.tileCollide = false;
                Projectile.ai[1] = 0f;
                Projectile.alpha = 255;
                ProjUtil.ExpandHitboxBy(Projectile, 128);
            }
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 10f)
            {
                Projectile.ai[0] = 10f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (System.Math.Abs(Projectile.velocity.X) < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            Projectile.rotation += Projectile.velocity.X * 0.1f;
        }
        /// <summary>
        /// 爆炸扩展为一百二十八像素范围；所属客户端生成三至四枚半伤毒刺与八至十二个四分之一伤毒云。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            ProjUtil.ExpandHitboxBy(Projectile, 128);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
            {
                int spikeCount = Main.rand.Next(3, 5);
                for (int index = 0; index < spikeCount; index++)
                {
                    Vector2 velocity = ProjUtil.RandomVelocity(100f, 70f, 100f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                        , velocity, ModContent.ProjectileType<BallisticPoisonBombSpike>()
                        , (int)(Projectile.damage * 0.5), 0f, Projectile.owner);
                }
                int cloudCount = Main.rand.Next(8, 13);
                for (int index = 0; index < cloudCount; index++)
                {
                    Vector2 velocity = ProjUtil.RandomVelocity(100f, 10f, 200f, 0.01f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                        , velocity, ModContent.ProjectileType<BallisticPoisonCloud>()
                        , (int)(Projectile.damage * 0.25), 1f, Projectile.owner, 0f
                        , Main.rand.Next(-45, 1));
                }
            }
            SpawnExplosionDust();
            SpawnExplosionGores();
        }
        /// <summary>生成五枚毒尘与九轮高速度火花尘。</summary>
        private void SpawnExplosionDust()
        {
            for (int index = 0; index < 5; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Demonite, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[dustIndex].scale = 0.5f;
                    Main.dust[dustIndex].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int index = 0; index < 9; index++)
            {
                int fireIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3f);
                Main.dust[fireIndex].noGravity = true;
                Main.dust[fireIndex].velocity *= 5f;
                fireIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f);
                Main.dust[fireIndex].velocity *= 2f;
            }
        }
        /// <summary>按目标版烟雾算法生成三组四向 Gore 云。</summary>
        private void SpawnExplosionGores()
        {
            if (Main.netMode == NetmodeID.Server)
                return;
            int goreCount = 3;
            Vector2 source = Projectile.Center - new Vector2(24f, 24f);
            for (int index = 0; index < goreCount; index++)
            {
                float velocityMult = 0.33f;
                if (index < goreCount / 3)
                    velocityMult = 0.66f;
                else if (index >= 2 * goreCount / 3)
                    velocityMult = 1f;
                SpawnGoreBurst(source, velocityMult);
            }
        }
        /// <summary>复现旧版爆炸烟雾的共用 Gore 对象速度缩放流程。</summary>
        private void SpawnGoreBurst(Vector2 source, float velocityMult)
        {
            int smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            Gore gore = Main.gore[smoke];
            gore.velocity *= velocityMult;
            gore.velocity.X += 1f;
            gore.velocity.Y += 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X -= 1f;
            gore.velocity.Y += 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X += 1f;
            gore.velocity.Y -= 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X -= 1f;
            gore.velocity.Y -= 1f;
        }
        /// <summary>命中 NPC 施加二百四十帧毒液并立即引爆。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Venom, 240);
            Projectile.Kill();
        }
        /// <summary>PvP 命中同样施加二百四十帧毒液并引爆。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Venom, 240);
            Projectile.Kill();
        }
    }
}
