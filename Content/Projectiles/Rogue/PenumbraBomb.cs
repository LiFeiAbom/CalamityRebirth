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
    /// 半影炸弹：三十二像素判定、三倍更新频率，淡入并沿速度方向旋转；
    /// 消失时按普通六枚或潜行九枚释放追踪灵魂，同时对一百一十像素范围造成一半伤害。
    /// </summary>
    internal sealed class PenumbraBomb : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前炸弹是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>直接复用半影物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/Penumbra";
        /// <summary>注册六格历史位置缓存与零号拖尾模式。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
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
        /// 使用三十二像素判定、一百五十帧寿命、三倍更新频率与盗贼伤害类型；
        /// 关闭物块碰撞、忽略水阻并从全透明逐步淡入。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            Projectile.extraUpdates = 2;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；逐帧按水平朝向调整绘制偏移，把透明度降到十后保持；
        /// 朝向随速度左右翻转并按速度角加半周旋转。随后每二或四个节拍生成一团暗影尘，
        /// 潜行形态同时追加一团随机速度的第二暗影尘并把节拍计时归零。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.ai[0]++;
            if (Projectile.direction == 1)
            {
                DrawOffsetX = -4;
                DrawOriginOffsetX = -5;
            }
            else
            {
                DrawOffsetX = -11;
                DrawOriginOffsetX = 5;
            }
            if (Projectile.alpha > 10)
                Projectile.alpha -= 7;
            else
                Projectile.alpha = 10;
            Projectile.spriteDirection = Projectile.direction
                = (Projectile.velocity.X > 0f).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation()
                + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                + MathHelper.ToRadians(180f) * Projectile.direction;
            float dustFrequency = StealthStrike ? 4f : 2f;
            if (Projectile.ai[0] != dustFrequency)
                return;
            Vector2 dustVelocity = Projectile.velocity * Main.rand.NextFloat(0.5f, 0.8f);
            int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                , Projectile.height, DustID.Shadowflame, dustVelocity.X, dustVelocity.Y
                , 0, new Color(38, 30, 43), 1.4f);
            Main.dust[dustIndex].velocity = dustVelocity;
            if (StealthStrike)
            {
                Vector2 extraVelocity = new(Main.rand.NextFloat(-3f, 3f)
                    , Main.rand.NextFloat(-3f, 3f));
                int extraIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Shadowflame, extraVelocity.X
                    , extraVelocity.Y, 0, new Color(38, 30, 43), 1.3f);
                Main.dust[extraIndex].velocity = extraVelocity;
            }
            Projectile.ai[0] = 0f;
        }
        /// <summary>
        /// 所属客户端按六十度步长生成六枚普通灵魂，或按四十度步长生成九枚潜行灵魂；
        /// 每枚以十三点径向速度飞出，伤害分别为主弹的百分之十五或百分之八。随后各端喷发
        /// 七十或一百粒暗影尘并播放爆炸音效；最后把命中框原地扩为一百一十像素、设置无限穿透
        /// 与十帧本地冷却，再以一半伤害执行一次范围命中。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                int angleStep = StealthStrike ? 40 : 60;
                float damageMultiplier = StealthStrike ? 0.08f : 0.15f;
                int randomRotation = Main.rand.Next(-30, 31);
                for (int angle = 0; angle < 360; angle += angleStep)
                {
                    Vector2 soulVelocity = new Vector2(13f, 13f).RotatedBy(
                        MathHelper.ToRadians(angle + randomRotation));
                    Projectile.NewProjectile(Projectile.GetSource_FromThis()
                        , Projectile.Center, soulVelocity
                        , ModContent.ProjectileType<PenumbraSoul>()
                        , (int)(Projectile.damage * damageMultiplier), 3f, Projectile.owner
                        , 0f, 0f);
                }
            }
            int maxDust = StealthStrike ? 100 : 70;
            for (int index = 0; index < maxDust; index++)
            {
                Vector2 dustVelocity = new(Main.rand.NextFloat(-6f, 6f)
                    , Main.rand.NextFloat(-6f, 6f));
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , DustID.Shadowflame, dustVelocity.X, dustVelocity.Y, 0
                    , new Color(38, 30, 43), 1.6f);
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.position.X -= Projectile.width / 2f;
            Projectile.position.Y -= Projectile.height / 2f;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 2;
            Projectile.Damage();
        }
        /// <summary>按全部历史位置绘制中心化残影与本体，不采用默认弹幕绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAllAfterimagesCentered(Projectile, lightColor);
            return false;
        }
        /// <summary>PvP 命中玩家时施加三百帧失明。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Blackout, 300);
        }
    }
}
