using System;
using System.IO;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 超新星炸弹：三十四像素判定、一次穿透、二百帧寿命并保留物块碰撞；
    /// 前二十帧产虹彩虹能量尘与照明，随后施加重力并减速，消失时生成大型爆炸、尖刺与追踪能量。
    /// </summary>
    internal sealed class SupernovaBomb : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>爆炸时临时扩大的命中框边长。</summary>
        private const int ExplosionSize = 128;
        /// <summary>潜行形态向上释放追踪能量的间隔。</summary>
        private const int StealthEnergyInterval = 8;
        /// <summary>潜行形态飞行能量的伤害倍率。</summary>
        private const float StealthEnergyDamage = 0.8f;
        /// <summary>当前炸弹是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部盗贼全局弹幕标记只在首个 AI 帧写入一次。</summary>
        private bool rogueMarked;
        /// <summary>直接复用超新星物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/Supernova";
        /// <summary>注册五格历史位置缓存与零号拖尾模式。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        /// <summary>把潜行状态写入额外 AI 数据，供服务端与其他客户端恢复潜行分支。</summary>
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(StealthStrike);
        }
        /// <summary>读取潜行状态，并在需要时同步当前已加载灾厄分支的全局潜行字段。</summary>
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            StealthStrike = reader.ReadBoolean();
            if (StealthStrike)
                DamageUtil.MarkStealthStrike(Projectile);
        }
        /// <summary>
        /// 使用三十四像素判定、一次穿透、二百帧寿命、物块碰撞与盗贼伤害类型。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = true;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；每帧有六分之一概率生成彩虹尘并添加半强度彩虹光。
        /// 前十个更新节拍只累积计时；之后把重力限制为每帧零点二，贴地时每帧把水平速度乘零点九七，
        /// 低于零点零一后归零并同步，同时按水平速度持续旋转。潜行形态每八帧由所属客户端
        /// 在正上方生成一枚八成伤害追踪能量。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            int dustType = ProjUtil.GetSupernovaDustType();
            if (Main.rand.NextBool(6))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, dustType, Projectile.velocity.X * 0.5f
                    , Projectile.velocity.Y * 0.5f);
            }
            Lighting.AddLight(Projectile.Center, Main.DiscoR * 0.5f / 255f
                , Main.DiscoG * 0.5f / 255f, Main.DiscoB * 0.5f / 255f);
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 10f)
            {
                Projectile.ai[0] = 10f;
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
            if (StealthStrike && Projectile.timeLeft % StealthEnergyInterval == 0
                && Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Vector2.UnitY * 2f, ModContent.ProjectileType<SupernovaHoming>()
                    , (int)(Projectile.damage * StealthEnergyDamage), Projectile.knockBack
                    , Projectile.owner, 0f, 0f);
            }
        }
        /// <summary>命中 NPC 时施加完整的混合元素减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>PvP 命中玩家时施加相同的混合元素减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>
        /// 消失时把判定框原地扩为一百二十八像素并播放爆炸音效；所属客户端生成等伤害大型爆炸，
        /// 三至四枚六成伤害尖刺，以及沿速度方向按六十度扇面成对伸出的六枚五成伤害追踪能量。
        /// 各端再生成五粒随机彩虹尘、九轮双速火炬尘与三轮爆炸烟雾 Gore。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = ExplosionSize;
            Projectile.height = ExplosionSize;
            Projectile.position -= Projectile.Size * 0.5f;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Vector2.Zero, ModContent.ProjectileType<SupernovaBoom>()
                    , Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0f);
                int spikeCount = Main.rand.Next(3, 5);
                for (int index = 0; index < spikeCount; index++)
                {
                    Vector2 spikeVelocity = ProjUtil.RandomVelocity(100f, 70f, 100f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                        , spikeVelocity, ModContent.ProjectileType<SupernovaSpike>()
                        , (int)(Projectile.damage * 0.6f), 0f, Projectile.owner, 0f, 0f);
                }
                float spread = MathHelper.Pi / 3f;
                double startAngle = Math.Atan2(Projectile.velocity.X, Projectile.velocity.Y)
                    - spread / 2f;
                double deltaAngle = spread / 6f;
                for (int pair = 0; pair < 3; pair++)
                {
                    double offsetAngle = startAngle + deltaAngle * (pair + pair * pair) / 2f
                        + 32f * pair;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis()
                        , Projectile.Center.X, Projectile.Center.Y
                        , (float)(Math.Sin(offsetAngle) * 2f)
                        , (float)(Math.Cos(offsetAngle) * 2f)
                        , ModContent.ProjectileType<SupernovaHoming>()
                        , (int)(Projectile.damage * 0.5f), Projectile.knockBack
                        , Projectile.owner, 0f, 0f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis()
                        , Projectile.Center.X, Projectile.Center.Y
                        , (float)(-Math.Sin(offsetAngle) * 2f)
                        , (float)(-Math.Cos(offsetAngle) * 2f)
                        , ModContent.ProjectileType<SupernovaHoming>()
                        , (int)(Projectile.damage * 0.5f), Projectile.knockBack
                        , Projectile.owner, 0f, 0f);
                }
            }
            int explosionDust = ProjUtil.GetSupernovaDustType();
            for (int index = 0; index < 5; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, explosionDust, 0f, 0f, 100, default, 2f);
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
            if (Main.netMode != NetmodeID.Server)
                SpawnExplosionSmoke();
        }
        /// <summary>按五格历史缓存绘制零号模式中心化残影与本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type]
                , lightColor, 1);
            return false;
        }
        /// <summary>
        /// 在非服务端生成三轮、每轮四枚烟雾 Gore；三轮速度倍率依次为零点六六、
        /// 零点三三与一，四枚烟雾分别朝左下、右下、左上和右上偏移。
        /// </summary>
        private void SpawnExplosionSmoke()
        {
            Vector2 source = Projectile.Center - new Vector2(24f, 24f);
            const int goreRounds = 3;
            for (int round = 0; round < goreRounds; round++)
            {
                float velocityMultiplier = round < goreRounds / 3 ? 0.66f
                    : (round >= 2 * goreRounds / 3 ? 1f : 0.33f);
                for (int direction = 0; direction < 4; direction++)
                {
                    int goreType = Main.rand.Next(61, 64);
                    int smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source
                        , default, goreType, 1f);
                    Gore gore = Main.gore[smoke];
                    gore.velocity *= velocityMultiplier;
                    gore.velocity.X += direction == 0 || direction == 2 ? 1f : -1f;
                    gore.velocity.Y += direction < 2 ? 1f : -1f;
                }
            }
        }
    }
}
