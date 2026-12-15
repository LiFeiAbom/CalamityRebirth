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
    /// 乏燃料容器主弹：前七十五帧匀速旋转飞行，之后受重力影响；
    /// 消失时播放下落酸尘与碎裂音效，并在下方最多八十格内找到地面后生成核爆。
    /// </summary>
    internal sealed class SpentFuelContainerProjectile : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前投掷物是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>直接复用乏燃料容器的物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/SpentFuelContainer";
        /// <summary>把潜行状态写入额外 AI 数据，供服务端与其他客户端恢复潜行标志。</summary>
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
        /// 使用二十二乘三十四判定、一次穿透、二百帧寿命和盗贼伤害类型。
        /// </summary>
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
        /// 首 AI 参数兼作飞行计时器；超过七十五帧后，竖直速度低于十时每帧增加零点一五，
        /// 并按当前速度大小换算成每帧旋转弧度。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 75f && Projectile.velocity.Y < 10f)
                Projectile.velocity.Y += 0.15f;
            Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length());
        }
        /// <summary>
        /// 在中心生成三十粒硫海酸尘并播放碎裂音效；所属客户端向下寻找八十格内的实心物块，
        /// 命中后生成等伤害、二点击退的核爆，并把潜行状态同步写入核爆。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            int dustType = GetAcidDustType();
            for (int index = 0; index < 30; index++)
            {
                Vector2 dustVelocity = new(Main.rand.NextFloat(-4f, 4f)
                    , Main.rand.NextFloat(-4f, 4f));
                Dust.NewDust(Projectile.Center, 1, 1, dustType, dustVelocity.X
                    , dustVelocity.Y, 0, default, 1.1f);
            }
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Bottom);
            if (Projectile.owner != Main.myPlayer
                || !WorldUtils.Find(Projectile.Top.ToTileCoordinates()
                    , Searches.Chain(new Searches.Down(80), new Conditions.IsSolid())
                    , out Point result))
                return;
            int nukeIndex = Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , result.ToVector2() * 16f, Vector2.Zero
                , ModContent.ProjectileType<SulphuricNukesplosion>()
                , Projectile.damage, 2f, Projectile.owner);
            if (!StealthStrike)
                return;
            Projectile nuke = Main.projectile[nukeIndex];
            DamageUtil.MarkStealthStrike(nuke);
            nuke.netUpdate = true;
        }
        /// <summary>取得当前已加载灾厄分支的硫海酸尘，全部缺失时回退为普通绿色尘。</summary>
        private static int GetAcidDustType()
        {
            int dustType = CalamityCompatUtil.GetFirstAvailableDustType(
                "SulfurousSeaAcid", "CalamityMod", "CalRD", "CalamityModClassicPreTrailer");
            return dustType > 0 ? dustType : DustID.GreenTorch;
        }
    }
}
