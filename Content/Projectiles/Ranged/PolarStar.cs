using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 极星弹：北辰鹦哥鱼的基础远程弹幕。
    /// ai[1] 为零时为普通弹，一为分裂弹，二为追踪爆炸弹。
    /// </summary>
    internal sealed class PolarStar : ModProjectile
    {
        /// <summary>绘制光束时采用的目标长度。</summary>
        private const float BeamLength = 40f;
        /// <summary>绘制光束时采用的横向厚度。</summary>
        private const float BeamThickness = 1.5f;
        /// <summary>
        /// 具备 10×10 判定、单次穿透、一帧额外更新和三百帧寿命。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 300;
        }
        /// <summary>
        /// 随时间逐渐显形，并按强化档位生成环绕尘、追踪目标或维持普通飞行。
        /// </summary>
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.ai[1] == 1f || Projectile.ai[1] == 2f)
                SpawnBoostVisuals();
            if (Projectile.ai[1] == 2f)
                ProjUtil.HomeInNPC(Projectile, 200f, 12f, 20f, !Projectile.tileCollide);
            else if (Projectile.ai[1] == 1f)
            {
                Projectile.localAI[0] = Math.Min(30f, Projectile.localAI[0] + 1f);
                DecreaseAlpha();
            }
            else
            {
                Projectile.localAI[0] = Math.Min(40f, Projectile.localAI[0] + 1.5f);
                DecreaseAlpha();
            }
        }
        /// <summary>每帧增加 25 点不透明度，最低归零。</summary>
        private void DecreaseAlpha()
        {
            if (Projectile.alpha > 0)
                Projectile.alpha = Math.Max(0, Projectile.alpha - 25);
        }
        /// <summary>有效敌人命中后刷新极星增益并累计一层能量；PvP 不参与叠层。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer || target.SpawnedFromStatue
                || (!target.boss && target.damage <= 5))
                return;
            Player owner = Main.player[Projectile.owner];
            owner.AddBuff(ModContent.BuffType<PolarisBoost>(), 180);
            owner.GetModPlayer<PolarisParrotfishPlayer>().RegisterHit();
        }
        /// <summary>撞墙时生成挖掘尘与撞击音效后销毁。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity
                , Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }
        /// <summary>
        /// 分裂弹销毁时生成二至四枚短光束，每枚继承 85% 当前伤害和一半击退。
        /// 追踪弹销毁时扩大一百五十像素判定，以一半伤害引爆一次范围命中。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = SoundID.Item62.Volume * 0.5f }
                , Projectile.position);
            if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                int splitCount = Main.rand.Next(2, 5);
                for (int i = 0; i < splitCount; i++)
                {
                    Vector2 splitVelocity = new(Main.rand.Next(-10, 11) * 2f
                        , Main.rand.Next(-10, 11) * 2f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.position
                        , splitVelocity, ModContent.ProjectileType<ChargedBlast2>()
                        , (int)(Projectile.damage * 0.85f), Projectile.knockBack * 0.5f
                        , Projectile.owner);
                }
            }
            if (Projectile.ai[1] == 2f)
                Explode();
        }
        /// <summary>由通用光束绘制器接管极星弹本体绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawBeam(Projectile, BeamLength, BeamThickness);
            return false;
        }
        /// <summary>强化弹使用双色环绕尘和尾部亮点，普通弹只逐渐显形。</summary>
        private void SpawnBoostVisuals()
        {
            Lighting.AddLight(Projectile.Center, 0.25f, 0f, 0.25f);
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 48f)
            {
                Projectile.localAI[0] = 0f;
                return;
            }
            for (int i = 0; i < 2; i++)
            {
                int dustType = i == 0 ? DustID.Electric : DustID.PurpleTorch;
                Vector2 offset = -Vector2.UnitY.RotatedBy(Projectile.localAI[0] * 0.1308997f
                    + i * MathHelper.Pi) * new Vector2(5f, 10f);
                int index = Dust.NewDust(Projectile.Center, 0, 0, dustType, 0f, 0f, 160
                    , default, i == 0 ? 1.5f : 1f);
                Dust dust = Main.dust[index];
                dust.noGravity = true;
                dust.position = Projectile.Center + offset;
                dust.velocity = Projectile.velocity;
                int centerIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType, 0f, 0f, 100, default, 0.8f);
                Dust centerDust = Main.dust[centerIndex];
                centerDust.noGravity = true;
                centerDust.velocity *= 0f;
            }
        }
        /// <summary>扩大追踪弹判定并执行一次不重复命中的半伤害范围结算。</summary>
        private void Explode()
        {
            Projectile.position = Projectile.Center;
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.position -= Projectile.Size * 0.5f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 2;
            Projectile.Damage();
            int dustAmount = 36;
            for (int i = 0; i < dustAmount; i++)
            {
                float angle = (i - (dustAmount / 2 - 1)) * MathHelper.TwoPi / dustAmount;
                Vector2 offset = Vector2.Normalize(Projectile.velocity)
                    * new Vector2(Projectile.width * 0.5f, Projectile.height) * 0.3f;
                Vector2 spawn = Projectile.Center
                    + offset.RotatedBy(angle);
                Vector2 dustVelocity = spawn - Projectile.Center;
                for (int layer = 1; layer <= 3; layer++)
                {
                    int dustType = i % 2 == 0 ? DustID.Electric : DustID.PurpleTorch;
                    Dust dust = Dust.NewDustPerfect(spawn + dustVelocity, dustType
                        , dustVelocity * (layer * 0.1f), 100, default, 2f);
                    dust.noGravity = true;
                }
            }
            bool alternate = Main.rand.NextBool();
            float angleStart = Main.rand.NextFloat(0f, MathHelper.TwoPi);
            for (float angle = 0f; angle < MathHelper.TwoPi; angle += 0.05f)
            {
                alternate = !alternate;
                float speed = 2f + (float)(Math.Sin(angleStart + angle * 3f) + 1f) * 2.5f;
                Vector2 velocity = angle.ToRotationVector2() * speed
                    * Main.rand.NextFloat(0.95f, 1.05f);
                Dust dust = Dust.NewDustPerfect(Projectile.Center
                    , alternate ? DustID.Electric : DustID.PurpleTorch, velocity);
                dust.noGravity = true;
                dust.customData = 0.025f;
                dust.scale = 2f;
            }
        }
    }
}
