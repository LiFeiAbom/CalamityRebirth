using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法帽随机释放的青蓝色追踪魔法伞，可穿透并生成棒球棍。</summary>
    internal sealed class MagicUmbrella : ModProjectile
    {
        /// <summary>注册十帧历史轨迹和召唤攻击标签。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }
        /// <summary>设置十次穿透、十帧本地免疫、三秒寿命和完全透明出生状态。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 10;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.alpha = 255;
        }
        /// <summary>旋转淡入后执行旧版追踪、返航和九速度冲刺循环。</summary>
        public override void AI()
        {
            Projectile.rotation += 0.075f;
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 50);
            ProjUtil.ChargingMinionAI(Projectile, MagicHat.Range, 1600f, 2200f
                , 150f, 0, 40f, 9f, 4f, new Vector2(0f, -60f), 40f, 9f
                , true, true);
        }
        /// <summary>以青蓝透明通道绘制伞面。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(75, 255, 255, Projectile.alpha);
        /// <summary>绘制十帧历史位置和当前伞面。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile
                , ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
        /// <summary>消失时释放十枚虹彩魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.RainbowTorch
                    , velocity.X, velocity.Y, 160
                    , new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), 0.75f);
                Main.dust[dust].noGravity = true;
            }
        }
        /// <summary>四分之一概率从命中目标上方生成一至两枚棒球棍。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(4))
                SpawnBats(target.Center);
        }
        /// <summary>PvP 命中沿用相同的棒球棍生成规则。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.rand.NextBool(4))
                SpawnBats(target.Center);
        }
        /// <summary>在目标上方偏移位置生成棒球棍，并按二十九速度追击目标。</summary>
        private void SpawnBats(Vector2 targetCenter)
        {
            for (int i = 0; i < Main.rand.Next(1, 3); i++)
            {
                Vector2 source = new(targetCenter.X + Main.rand.Next(-400, 401)
                    , targetCenter.Y - Main.rand.Next(500, 801));
                Vector2 velocity = targetCenter - source;
                velocity.X += Main.rand.Next(-100, 101);
                velocity = velocity.SafeNormalize(Vector2.UnitY) * 29f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), source, velocity
                    , ModContent.ProjectileType<MagicBat>()
                    , (int)(Projectile.damage * Main.rand.NextFloat(0.3f, 0.6f))
                    , Projectile.knockBack * Main.rand.NextFloat(0.7f, 1f)
                    , Projectile.owner);
            }
        }
    }
}
