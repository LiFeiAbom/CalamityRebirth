using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 从上下两侧射向目标的恶魔叉高速近战弹幕。
    /// </summary>
    internal sealed class DemonFork : ModProjectile
    {
        /// <summary>注册八格速度残影。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }
        /// <summary>
        /// 配置高更新率、穿墙且单次穿透的恶魔叉。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 5;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.alpha = 180;
            Projectile.timeLeft = 300;
        }
        /// <summary>
        /// 清除异常坐标，生成暗影拖尾，并让贴图朝向飞行方向。
        /// </summary>
        public override void AI()
        {
            if (Projectile.position.HasNaNs())
            {
                Projectile.Kill();
                return;
            }
            int dustType = Utils.SelectRandom(Main.rand, [173, 235, 172]);
            bool insideTile = WorldGen.SolidTile(Framing.GetTileSafely(
                (int)Projectile.position.X / 16, (int)Projectile.position.Y / 16));
            Dust trail = Main.dust[Dust.NewDust(Projectile.position, Projectile.width
                , Projectile.height, dustType, 0f, 0f, 0, default, 1f)];
            trail.position = Projectile.Center;
            trail.velocity = Vector2.Zero;
            trail.noGravity = true;
            trail.noLight = insideTile;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }
        /// <summary>命中 NPC 时附加暗影焰与着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 90);
            target.AddBuff(BuffID.OnFire, 180);
        }
        /// <summary>PvP 使用本工程暗影焰并保留相同着火时长。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            ShadowflameII.ApplyToPlayer(target, 90);
            target.AddBuff(BuffID.OnFire, 180);
        }
        /// <summary>消失时播放爆炸声并生成两轮暗影尘土。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            bool insideTile = WorldGen.SolidTile(Framing.GetTileSafely(
                (int)Projectile.position.X / 16, (int)Projectile.position.Y / 16));
            for (int i = 0; i < 4; i++)
            {
                int dustType = Utils.SelectRandom(Main.rand, [173, 235, 172]);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , dustType, 0f, 0f, 100, default, 1.5f);
            }
            for (int i = 0; i < 4; i++)
            {
                int dustType = Utils.SelectRandom(Main.rand
                    , [173, DustID.LifeDrain, 172]);
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType, 0f, 0f, 0, default, 2.5f);
                Dust burst = Main.dust[dustIndex];
                burst.noGravity = true;
                burst.velocity *= 3f;
                burst.noLight = insideTile;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType, 0f, 0f, 100, default, 1.5f);
                Dust spray = Main.dust[dustIndex];
                spray.velocity *= 2f;
                spray.noGravity = true;
                spray.noLight = insideTile;
            }
        }
        /// <summary>绘制八格残影后由辅助方法绘制本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Type]
                , lightColor, 1);
            return false;
        }
        /// <summary>使用原行为的浅灰色半透明着色。</summary>
        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(200, 200, 200, Projectile.alpha);
        }
    }
}
