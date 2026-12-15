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
    /// 终焉破灭者药瓶：使用燃烧瓶投掷 AI 飞行，潜行形态每十帧在原地滴落一份焦油；
    /// 消失时生成熔毁爆炸、焦油团与成组火焰尘。
    /// </summary>
    internal sealed class TotalityFlask : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前药瓶是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>直接复用终焉破灭者的物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/TotalityBreakers";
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
        /// 使用二十像素判定、一次穿透、一百八十帧寿命和燃烧瓶投掷 AI。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.aiStyle = ProjAIStyleID.MolotovCocktail;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；潜行形态每十帧由所属客户端在原地生成一份半伤焦油。
        /// 每帧在药瓶局部偏置点生成一粒沿旋转切线运动的火炬尘。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (StealthStrike && Projectile.timeLeft % 10 == 0
                && Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Vector2.Zero, ModContent.ProjectileType<TotalityTar>()
                    , (int)(Projectile.damage * 0.6f), Projectile.knockBack
                    , Projectile.owner, 0f, 0f);
            }
            Vector2 spinningPoint = new(4f, -8f);
            if (Projectile.direction == -1)
                spinningPoint.X = -4f;
            Vector2 spinOffset = spinningPoint.RotatedBy((double)Projectile.rotation
                , Vector2.Zero);
            int dustIndex = Dust.NewDust(Projectile.Center + spinOffset - Vector2.One * 5f
                , 4, 4, DustID.Torch, 0f, 0f, 0, new Color(), 1f);
            Dust dust = Main.dust[dustIndex];
            dust.scale = 1.5f;
            dust.noGravity = true;
            dust.velocity = dust.velocity * 0.25f + Vector2.Normalize(spinOffset) * 1f;
            dust.velocity = dust.velocity.RotatedBy(-MathHelper.PiOver2
                * Projectile.direction, Vector2.Zero);
        }
        /// <summary>
        /// 仅所属客户端在消失时播放碎裂音效并生成等伤害熔毁爆炸；
        /// 随后爆发暗色尘、烟雾与高速火炬尘，并散射二至三个三分之一伤焦油团。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
            int meltdown = Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , Projectile.Center, Vector2.Zero, ModContent.ProjectileType<TotalMeltdown>()
                , Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0f);
            Main.projectile[meltdown].Center = Projectile.Center;
            Vector2 dustRect = new(20f, 20f);
            for (int index = 0; index < 5; index++)
            {
                Dust.NewDust(Projectile.Center - dustRect / 2f, (int)dustRect.X
                    , (int)dustRect.Y, DustID.SpookyWood, 0f, 0f, 0, Color.Red, 1f);
            }
            for (int index = 0; index < 10; index++)
            {
                int smokeIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Smoke, 0f, 0f
                    , 100, new Color(), 1.5f);
                Main.dust[smokeIndex].velocity *= 1.4f;
            }
            for (int index = 0; index < 20; index++)
            {
                int fastIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Torch, 0f, 0f
                    , 100, new Color(), 2.5f);
                Main.dust[fastIndex].noGravity = true;
                Main.dust[fastIndex].velocity *= 5f;
                int slowIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Torch, 0f, 0f
                    , 100, new Color(), 1.5f);
                Main.dust[slowIndex].velocity *= 3f;
            }
            int tarAmount = Main.rand.Next(2, 4);
            for (int index = 0; index < tarAmount; index++)
            {
                Vector2 velocity = ProjUtil.RandomVelocity(100f, 70f, 100f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , velocity, ModContent.ProjectileType<TotalityTar>()
                    , (int)(Projectile.damage * 0.3f), 0f, Main.myPlayer, 0f, 0f);
            }
        }
    }
}
