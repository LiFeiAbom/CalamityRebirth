using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 封印奇点主弹：先旋转飞行，七十帧后逐渐减速；消失时生成黑洞并散射三枚碎片。
    /// </summary>
    internal sealed class SealedSingularityProj : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>记录本次投掷是否由潜行打击触发，并同步给生成的黑洞。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>主弹复用物品贴图，不单独占用弹幕图片。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/SealedSingularity";
        /// <summary>使用三十四像素判定、一次穿透和一百八十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>前七十帧按朝向旋转，之后每帧将速度缩短至百分之九十六。</summary>
        public override void AI()
        {
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] >= 70f)
            {
                Projectile.velocity.X *= 0.96f;
                Projectile.velocity.Y *= 0.96f;
            }
            else
            {
                Projectile.rotation += 0.3f * Projectile.direction;
            }
        }
        /// <summary>
        /// 命中、撞墙或超时消失时仅由所属客户端播放碎裂音效；
        /// 在中心生成黑洞，并以主弹伤害的四分之一向反向随机散射三枚碎片。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
            int blackholeIndex = Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , Projectile.Center, Vector2.Zero
                , ModContent.ProjectileType<SealedSingularityBlackhole>(), Projectile.damage
                , Projectile.knockBack, Projectile.owner, StealthStrike ? -180f : 0f, 0f);
            Projectile blackhole = Main.projectile[blackholeIndex];
            blackhole.Center = Projectile.Center;
            if (StealthStrike)
            {
                DamageUtil.MarkStealthStrike(blackhole);
                blackhole.netUpdate = true;
            }
            for (int index = 0; index < 3; index++)
            {
                float speedX = -Projectile.velocity.X * Main.rand.Next(40, 70) * 0.01f
                    + Main.rand.Next(-20, 21) * 0.4f;
                float speedY = -Projectile.velocity.Y * Main.rand.Next(40, 70) * 0.01f
                    + Main.rand.Next(-20, 21) * 0.4f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis()
                    , Projectile.Center.X + speedX, Projectile.Center.Y + speedY, speedX, speedY
                    , ModContent.ProjectileType<SealedSingularityGore>()
                    , (int)(Projectile.damage * 0.25), 0f, Projectile.owner, index, 0f);
            }
        }
    }
}
