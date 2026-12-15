using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法伞命中后召唤的棒球棍，沿用旧版盗贼伤害分类。</summary>
    internal sealed class MagicBat : ModProjectile
    {
        /// <summary>注册为召唤物攻击衍生弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置单次命中、二点五秒寿命和当前灾厄分支的盗贼伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 150;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>按飞行速度旋转棒球棍，保持四十五度相对于速度方向。</summary>
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }
        /// <summary>以青绿色发光通道绘制棒球棍。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(80, 200, 120, Projectile.alpha);
        /// <summary>消失时释放十枚冰蓝魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.IceRod
                    , velocity.X, velocity.Y, 50, default, 1.2f);
                Main.dust[dust].noGravity = true;
            }
        }
        /// <summary>以贴图中心绘制，避免默认贴图原点偏差。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition
                , null, Projectile.GetAlpha(lightColor), Projectile.rotation
                , texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
