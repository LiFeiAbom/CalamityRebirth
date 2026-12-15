using System;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 终焉焦油：受重力影响并可穿透多个目标，命中使 NPC 浸油并着火；
    /// 消失时播放燃烧音效、喷发焦烟与火炬尘，并散射二至三团追踪火焰。
    /// </summary>
    internal sealed class TotalityTar : ModProjectile
    {
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>
        /// 使用十四像素判定、无限穿透、三十帧寿命，并设置十帧本地 NPC 命中冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 前五帧逐步加强重力，贴地时逐帧衰减水平速度，低速上升阶段额外阻尼，
        /// 竖直下落速度限制为十六；旋转角随水平速度更新并最终覆盖为限制后的倾角。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Projectile.velocity.X != Projectile.velocity.X)
                Projectile.velocity.X *= -0.1f;
            if (Projectile.velocity.X != Projectile.velocity.X)
                Projectile.velocity.X *= -0.5f;
            if (Projectile.velocity.Y != Projectile.velocity.Y && Projectile.velocity.Y > 1f)
                Projectile.velocity.Y *= -0.5f;
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 5f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Math.Abs(Projectile.velocity.X) < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            Projectile.rotation += Projectile.velocity.X * 0.1f;
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            Projectile.rotation = -Projectile.velocity.X * 0.05f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
        }
        /// <summary>命中 NPC 时解除浸油免疫并施加六百帧浸油与二百四十帧着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.buffImmune[BuffID.Oiled])
                target.buffImmune[BuffID.Oiled] = false;
            target.AddBuff(BuffID.Oiled, 600);
            target.AddBuff(BuffID.OnFire, 240);
        }
        /// <summary>PvP 命中只施加二百四十帧着火，不追加浸油。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 240);
        }
        /// <summary>
        /// 消失时播放火焰音效并喷发暗色尘、烟雾与高速火炬尘；
        /// 所属客户端再随机散射二至三团等伤害火焰。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
            Vector2 dustRect = new(20f, 20f);
            for (int index = 0; index < 3; index++)
            {
                Dust.NewDust(Projectile.Center - dustRect / 2f, (int)dustRect.X
                    , (int)dustRect.Y, DustID.SpookyWood, 0f, 0f, 0, Color.Red, 1f);
            }
            for (int index = 0; index < 5; index++)
            {
                int smokeIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Smoke, 0f, 0f
                    , 100, new Color(), 1.5f);
                Main.dust[smokeIndex].velocity *= 1.4f;
            }
            for (int index = 0; index < 10; index++)
            {
                int fastIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Torch, 0f, 0f
                    , 100, new Color(), 2.5f);
                Main.dust[fastIndex].noGravity = true;
                Main.dust[fastIndex].velocity *= 5f;
                int slowIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Torch, 0f, 0f
                    , 100, new Color(), 1.5f);
                Main.dust[slowIndex].velocity *= 3f;
            }
            int fireAmount = Main.rand.Next(2, 4);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int index = 0; index < fireAmount; index++)
            {
                Vector2 velocity = ProjUtil.RandomVelocity(100f, 70f, 100f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , velocity, ModContent.ProjectileType<TotalityFire>()
                    , Projectile.damage, 1f, Main.myPlayer, 0f, 0f);
            }
        }
    }
}
