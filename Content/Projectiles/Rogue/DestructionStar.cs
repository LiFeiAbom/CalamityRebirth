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
    /// 毁灭之星主体：九十四像素绘制尺寸、四十七像素圆形判定、十六次穿透与三百帧寿命；
    /// 持续旋转并记录命中的 NPC 或 PvP 玩家，消失时按命中数散射半伤毁灭弹。
    /// </summary>
    internal sealed class DestructionStar : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>圆形角点命中半径。</summary>
        private const float Radius = 47f;
        /// <summary>已命中的目标数量，用于决定毁灭弹数量。</summary>
        private int hitCount;
        /// <summary>当前星体是否由潜行打击生成，潜行形态固定使用十六枚毁灭弹。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>直接复用毁灭之星的物品贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Items/Weapons/Rogue/StarofDestruction";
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
        /// 使用九十四像素判定、十六次穿透、十帧本地 NPC 命中冷却、三百帧寿命，
        /// 并忽略水阻和物块碰撞。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 94;
            Projectile.height = 94;
            Projectile.friendly = true;
            Projectile.penetrate = 16;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；每八次更新有八分之一概率生成一粒跟随速度一半的暗色尘，
        /// 并按水平速度符号每帧旋转八度；潜行形态或命中超过十六次时把计数固定为十六。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Main.rand.NextBool(8))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, DustID.SpookyWood, Projectile.velocity.X * 0.5f
                    , Projectile.velocity.Y * 0.5f);
            }
            Projectile.rotation += System.Math.Sign(Projectile.velocity.X)
                * MathHelper.ToRadians(8f);
            if (StealthStrike || hitCount > 16)
                hitCount = 16;
        }
        /// <summary>命中 NPC 时累计毁灭弹数量。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitCount++;
        }
        /// <summary>命中 PvP 玩家时同样累计毁灭弹数量。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            hitCount++;
        }
        /// <summary>以物品贴图中心、旋转、透明度与缩放执行固定中心绘制。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null
                , Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f
                , Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>取中心到目标矩形四角的最短距离，小于等于四十七像素时命中。</summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float distance1 = Vector2.Distance(Projectile.Center, targetHitbox.TopLeft());
            float distance2 = Vector2.Distance(Projectile.Center, targetHitbox.TopRight());
            float distance3 = Vector2.Distance(Projectile.Center, targetHitbox.BottomLeft());
            float distance4 = Vector2.Distance(Projectile.Center, targetHitbox.BottomRight());
            float minimumDistance = distance1;
            if (distance2 < minimumDistance)
                minimumDistance = distance2;
            if (distance3 < minimumDistance)
                minimumDistance = distance3;
            if (distance4 < minimumDistance)
                minimumDistance = distance4;
            return minimumDistance <= Radius;
        }
        /// <summary>
        /// 消失时播放爆炸音效并生成十团扩张烟雾；所属客户端按当前命中数生成等量毁灭弹，
        /// 每枚毁灭弹造成星体一半伤害、零击退，并以方向范围一百、速度七至十的随机速度飞出。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Vector2 dustRect = new(20f, 20f);
            for (int index = 0; index < 10; index++)
            {
                int smokeIndex = Dust.NewDust(Projectile.Center - dustRect / 2f
                    , (int)dustRect.X, (int)dustRect.Y, DustID.Smoke, 0f, 0f
                    , 100, new Color(), 1.5f);
                Main.dust[smokeIndex].velocity *= 1.4f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int index = 0; index < hitCount; index++)
            {
                Vector2 velocity = ProjUtil.RandomVelocity(100f, 70f, 100f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , velocity, ModContent.ProjectileType<DestructionBolt>()
                    , (int)(Projectile.damage * 0.5f), 0f, Main.myPlayer, 0f, 0f);
            }
        }
    }
}
