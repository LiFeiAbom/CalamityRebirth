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
    /// 电击手雷主弹：受重力影响并在撞击物块时记录反弹方向后销毁；
    /// 消失时按撞击方向散射追踪电击弹，潜行形态额外生成电击光环与范围爆炸。
    /// </summary>
    internal sealed class ShockGrenadeProjectile : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>物品贴图的原始宽度。</summary>
        private const int SpriteWidth = 14;
        /// <summary>物品贴图的原始高度。</summary>
        private const int SpriteHeight = 30;
        /// <summary>当前手雷是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>直接复用物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/ShockGrenade";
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
        /// <summary>使用十像素判定、一次穿透、一百八十帧寿命与盗贼伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>首帧写入盗贼类型标记；每帧增加零点一重力且上限十六，并沿朝向旋转零点二弧度。</summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.velocity.Y += 0.1f;
            if (Projectile.velocity.Y >= 16f)
                Projectile.velocity.Y = 16f;
            Projectile.rotation += Projectile.direction * 0.2f;
        }
        /// <summary>
        /// 撞墙时播放碎块碰撞并记录水平、竖直反弹方向到本地 AI 参数，
        /// 随后立即销毁手雷并阻止弹幕继续反弹。
        /// </summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity
                , Projectile.width, Projectile.height);
            Projectile.localAI[0] = 0f;
            Projectile.localAI[1] = 0f;
            if (Projectile.velocity.X != oldVelocity.X)
            {
                if (oldVelocity.X < 0f)
                    Projectile.localAI[0] = 1f;
                if (oldVelocity.X > 0f)
                    Projectile.localAI[0] = -1f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y < 0f)
                    Projectile.localAI[1] = 1f;
                if (oldVelocity.Y > 0f)
                    Projectile.localAI[1] = -1f;
            }
            Projectile.Kill();
            return false;
        }
        /// <summary>以物品贴图中心为锚点，按弹幕位置、旋转、光照和缩放绘制本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null
                , Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f
                , Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>使用原始十四乘三十中心绘制固定白色发光覆盖层，并跟随弹幕旋转。</summary>
        public override void PostDraw(Color lightColor)
        {
            Vector2 origin = new(SpriteWidth / 2f, SpriteHeight / 2f);
            Texture2D glow = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Items/Weapons/Rogue/ShockGrenadeGlow").Value;
            Main.spriteBatch.Draw(glow, Projectile.Center - Main.screenPosition, null
                , Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
        }
        /// <summary>
        /// 消失时播放爆炸与潜行充能音效，由所属客户端散射五至十枚半伤追踪电击弹；
        /// 潜行形态额外生成四分之一伤害电击光环，三者后生成等伤害范围爆炸。
        /// 散射方向会翻转并叠加撞墙记录，以保持反弹后的电击扇面指向正确。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item94.WithVolumeScale(0.75f), Projectile.position);
            if (StealthStrike)
                SoundEngine.PlaySound(SoundID.Item93.WithVolumeScale(0.5f), Projectile.position);
            if (Projectile.owner != Main.myPlayer)
                return;
            int boltCount = Main.rand.Next(5, 11);
            for (int index = 0; index < boltCount; index++)
            {
                Vector2 boltVelocity = new(Main.rand.NextFloat(-1f, 1f)
                    , Main.rand.NextFloat(-2f, 2f));
                if (Projectile.localAI[0] != 0f)
                    boltVelocity.X *= -1f;
                if (Projectile.localAI[1] != 0f)
                    boltVelocity.Y *= -1f;
                boltVelocity.X += Projectile.localAI[0];
                boltVelocity.Y += Projectile.localAI[1] * 2f;
                boltVelocity.Normalize();
                boltVelocity *= 10f;
                int boltType = Main.rand.Next(0, 2);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , boltVelocity, ModContent.ProjectileType<ShockGrenadeBolt>()
                    , Projectile.damage / 2, 0f, Projectile.owner, boltType
                    , StealthStrike ? 1f : 0f);
            }
            if (StealthStrike)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , Vector2.Zero, ModContent.ProjectileType<ShockTeslaAura>()
                    , Projectile.damage / 4, 1f, Projectile.owner, 0f, 0f);
            }
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                , Vector2.Zero, ModContent.ProjectileType<ShockGrenadeExplosion>()
                , Projectile.damage, 3f, Projectile.owner, 0f, 0f);
        }
    }
}
