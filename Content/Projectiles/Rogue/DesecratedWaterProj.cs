using System.IO;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 亵渎之水投掷物：使用飞刀类投掷 AI 飞行，消失时爆发暗紫色尘雾并生成追踪魔泡；
    /// 潜行形态会提高魔泡数量，并把减益标记传给每个魔泡。
    /// </summary>
    internal sealed class DesecratedWaterProj : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前投掷物是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>直接复用亵渎之水的物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/DesecratedWater";
        /// <summary>把潜行状态写入额外 AI 数据，供服务端与其他客户端恢复潜行标记。</summary>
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
        /// 使用二十五乘二十五判定、一次穿透、三百帧寿命与飞刀类投掷 AI。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 25;
            Projectile.height = 25;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            Projectile.timeLeft = 300;
            AIType = ProjectileID.ThrowingKnife;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 播放碎裂音效并生成十粒暗色尘与二十轮紫色魔尘；所属客户端再生成魔泡，
        /// 普通形态随机五至十枚，潜行形态随机十至十五枚，每枚造成主弹一半伤害与一点击退。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
            Vector2 dustRect = new(20f, 20f);
            for (int index = 0; index < 10; index++)
            {
                Dust.NewDust(Projectile.Center - dustRect / 2f, (int)dustRect.X
                    , (int)dustRect.Y, DustID.SpookyWood, 0f, 0f);
            }
            for (int index = 0; index < 20; index++)
            {
                int fastDust = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.BubbleBurst_Purple
                    , 0f, 0f, 100, new Color(), 2.5f);
                Main.dust[fastDust].noGravity = true;
                Main.dust[fastDust].velocity *= 5f;
                int slowDust = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.BubbleBurst_Purple
                    , 0f, 0f, 100, new Color(), 1.5f);
                Main.dust[slowDust].velocity *= 3f;
            }
            int bubbleCount = StealthStrike
                ? Main.rand.Next(10, 16)
                : Main.rand.Next(5, 11);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int index = 0; index < bubbleCount; index++)
            {
                Vector2 bubbleVelocity = new(Main.rand.Next(-100, 101)
                    , Main.rand.Next(-100, 101));
                bubbleVelocity.Normalize();
                bubbleVelocity *= Main.rand.Next(10, 201) * 0.01f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis()
                    , Projectile.Center.X, Projectile.Center.Y
                    , bubbleVelocity.X, bubbleVelocity.Y
                    , ModContent.ProjectileType<DesecratedBubble>()
                    , (int)(Projectile.damage * 0.5f), 1f, Projectile.owner
                    , StealthStrike ? 1f : 0f, 1f);
            }
        }
        /// <summary>
        /// 以物品贴图中心为锚点，按弹幕当前位置、旋转、透明度与缩放进行手动精确定位绘制。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null
                , Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f
                , Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
