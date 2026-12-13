using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 龙息弹丸：四乘四快速弹体，十次额外更新、一次穿透和一百八十帧寿命。
    /// 命中施加原版着火，死亡时生成独立五帧龙焰爆炸。
    /// </summary>
    internal sealed class DragonsBreathRound : ModProjectile
    {
        /// <summary>登记十点拖尾缓存。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        /// <summary>配置高速单次穿透龙焰弹体。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.extraUpdates = 10;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }
        /// <summary>沿速度方向旋转弹体，并在出发四帧后持续生成橙红火焰尘。</summary>
        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction
                = (Projectile.velocity.X > 0f).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation()
                + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                + MathHelper.ToRadians(90f) * Projectile.direction;
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] <= 4f)
                return;
            float trailX = Projectile.velocity.X / 3f;
            float trailY = Projectile.velocity.Y / 3f;
            int index = Dust.NewDust(new Vector2(Projectile.position.X + 4f
                , Projectile.position.Y + 4f), Projectile.width - 8, Projectile.height - 8
                , DustID.Flare, 0f, 0f, 100, default, 2f);
            Dust dust = Main.dust[index];
            dust.noGravity = true;
            dust.velocity *= 0.1f;
            dust.velocity += Projectile.velocity * 0.1f;
            dust.position -= new Vector2(trailX, trailY);
            if (!Main.rand.NextBool(20))
                return;
            int extra = Dust.NewDust(new Vector2(Projectile.position.X + 4f
                , Projectile.position.Y + 4f), Projectile.width - 8, Projectile.height - 8
                , DustID.Flare, 0f, 0f, 100, default, 0.6f);
            Main.dust[extra].velocity *= 0.25f;
            Main.dust[extra].velocity += Projectile.velocity * 0.5f;
        }
        /// <summary>拥有者生成龙焰爆炸，并以随机参数控制最终爆炸尺寸。</summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                , Vector2.Zero, ModContent.ProjectileType<DragonsBreathExplosion>()
                , Projectile.damage, Projectile.knockBack, Projectile.owner, 0f
                , 0.85f + Main.rand.NextFloat() * 1.15f);
        }
        /// <summary>NPC 命中施加三百帧原版着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
        /// <summary>按十点历史位置绘制拖尾。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }
}
