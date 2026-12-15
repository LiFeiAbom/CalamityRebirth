using System.IO;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 圣化之水投掷物：前七十五帧匀速旋转飞行，之后缓慢受重力影响；
    /// 消失时在下方最多八十格内寻找实心物块并生成一道或三道火柱。
    /// </summary>
    internal sealed class ConsecratedWaterProjectile : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前圣水瓶是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>直接复用圣化之水的物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/ConsecratedWater";
        /// <summary>把潜行状态写入额外 AI 数据，确保服务端与其他客户端一致识别潜行攻击。</summary>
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
        /// <summary>使用二十二乘三十四判定、一次穿透、二百帧寿命和盗贼伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = true;
            Projectile.alpha = 0;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 累计飞行时间；超过七十五帧后，竖直速度低于十时每帧增加零点一五，
        /// 并按当前速度大小换算成每帧旋转弧度。
        /// </summary>
        public override void AI()
        {
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 75f && Projectile.velocity.Y < 10f)
                Projectile.velocity.Y += 0.15f;
            Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length());
        }
        /// <summary>
        /// 在中心生成三十粒蓝色水晶尘并播放碎裂音效；
        /// 所属客户端按潜行状态向下搜索落点，再生成一至三道等伤害火柱。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            for (int index = 0; index < 30; index++)
            {
                Vector2 dustVelocity = new(Main.rand.NextFloat(-4f, 4f)
                    , Main.rand.NextFloat(-4f, 4f));
                Dust.NewDust(Projectile.Center, 1, 1, DustID.BlueCrystalShard
                    , dustVelocity.X, dustVelocity.Y, 0, default, 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Bottom);
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[1] == 0f)
            {
                SpawnPillar(Projectile.Top);
                return;
            }
            if (Projectile.ai[1] != 1f)
                return;
            for (float index = -1f; index <= 1f; index += 1f)
            {
                Vector2 start = Projectile.Top
                    + index * Main.rand.NextFloat(56f, 108f) * Vector2.UnitX;
                SpawnPillar(start);
            }
        }
        /// <summary>
        /// 从指定世界坐标所在的图格向下搜索最多八十格；命中实心物块时，
        /// 以该图格左上角为位置生成等伤害、二点击退的火柱。
        /// </summary>
        /// <param name="start">开始向下搜索的世界坐标。</param>
        private void SpawnPillar(Vector2 start)
        {
            if (!WorldUtils.Find(start.ToTileCoordinates()
                , Searches.Chain(new Searches.Down(80), new Conditions.IsSolid())
                , out Point result))
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , result.ToVector2() * 16f, Vector2.Zero
                , ModContent.ProjectileType<BlueFlamePillar>(), Projectile.damage
                , 2f, Projectile.owner);
        }
    }
}
