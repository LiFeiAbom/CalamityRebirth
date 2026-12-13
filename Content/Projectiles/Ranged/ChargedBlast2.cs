using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 极星分裂弹：北辰鹦哥鱼十层强化后由极星弹生成的小型穿透光束。
    /// </summary>
    internal sealed class ChargedBlast2 : ModProjectile
    {
        /// <summary>分裂光束使用与极星弹相同的纹理资源。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/Ranged/PolarStar";
        /// <summary>绘制光束时采用的目标长度。</summary>
        private const float BeamLength = 100f;
        /// <summary>绘制光束时采用的横向厚度。</summary>
        private const float BeamThickness = 3f;
        /// <summary>配置 5×5 判定、三次穿透、两帧额外更新和两百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 5;
            Projectile.height = 5;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.alpha = 255;
            Projectile.timeLeft = 200;
        }
        /// <summary>逐渐显形、提供蓝色照明，并根据朝向缓慢旋转。</summary>
        public override void AI()
        {
            if (Projectile.alpha > 0)
                Projectile.alpha = System.Math.Max(0, Projectile.alpha - 25);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0f, 0.3f, 0.7f);
        }
        /// <summary>由通用光束绘制器接管分裂光束绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawBeam(Projectile, BeamLength, BeamThickness);
            return false;
        }
        /// <summary>撞墙时消耗一次穿透并反弹；穿透耗尽后销毁。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            Projectile.penetrate--;
            if (Projectile.penetrate <= 0)
            {
                Projectile.Kill();
                return false;
            }
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        /// <summary>命中后把目标的本地无敌帧缩短为三帧，维持原始高频分裂输出。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 3;
        }
        /// <summary>销毁时生成一枚彩色消散尘。</summary>
        public override void OnKill(int timeLeft)
        {
            Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                , Projectile.height, DustID.Electric, Projectile.oldVelocity.X * 0.5f
                , Projectile.oldVelocity.Y * 0.5f);
        }
    }
}
