using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>瓶中沙尘暴的投掷物：飞行结束时爆发普通或潜行沙尘云。</summary>
    internal sealed class DuststormInABottleProj : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前投掷物是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>直接复用物品贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Items/Weapons/Rogue/DuststormInABottle";
        /// <summary>使用二十像素判定、一次穿透、180 帧寿命和飞刀 AI 类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            AIType = ProjectileID.ThrowingKnife;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>消失时生成十五粒沙尘，并由所属客户端生成普通或潜行沙尘云。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Center);
            for (int index = 0; index < 15; index++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.UnusedBrown, Projectile.oldVelocity.X
                    , Projectile.oldVelocity.Y);
            }
            int cloudCount = Main.rand.Next(20, 31);
            if (StealthStrike)
                cloudCount *= 2;
            int projectileType = StealthStrike
                ? ModContent.ProjectileType<DuststormCloudStealth>()
                : ModContent.ProjectileType<DuststormCloud>();
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int index = 0; index < cloudCount; index++)
            {
                Vector2 velocity = ProjUtil.RandomVelocity(100f, 10f, 200f, 0.01f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , velocity, projectileType, Projectile.damage
                    , Projectile.knockBack * 0.5f, Projectile.owner
                    , StealthStrike ? 1f : 0f, Main.rand.Next(-45, 1));
            }
        }
    }
}
