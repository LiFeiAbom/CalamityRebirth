using System;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 终焉火焰：三帧循环动画、两帧历史位置残影，碰到物块后保留生命并改变朝向；
    /// 受重力与贴地阻尼影响，命中 NPC 或 PvP 玩家时施加一百二十帧着火。
    /// </summary>
    internal sealed class TotalityFire : ModProjectile
    {
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>控制首次帧随机化只在生成后的首个 AI 帧执行一次。</summary>
        private bool initialized;
        /// <summary>注册三帧循环动画与两格历史位置缓存，使用零号拖尾模式。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 2;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        /// <summary>
        /// 使用十四像素判定、无限穿透、一百二十帧寿命与本地 NPC 一次性受击冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；按下降或抛射状态设置朝向并递减朝向计时，
        /// 每七次更新推进一帧动画，随后执行与焦油一致的重力、阻尼及速度上限公式。
        /// 最后按四分之一和十分之一概率生成两种火炬尘。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Projectile.ai[1] > 0f)
                Projectile.rotation = -Projectile.velocity.X * 0.05f + MathHelper.PiOver2;
            else
                Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.ai[1]--;
            if (!initialized)
            {
                initialized = true;
                Projectile.frame = Main.rand.Next(Main.projFrames[Projectile.type]);
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.frame = 0;
            if (Projectile.velocity.X != Projectile.velocity.X)
                Projectile.velocity.X *= -0.1f;
            if (Projectile.velocity.X != Projectile.velocity.X)
                Projectile.velocity.X *= -0.5f;
            if (Projectile.velocity.Y != Projectile.velocity.Y && Projectile.velocity.Y > 1f)
                Projectile.velocity.Y *= -0.5f;
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 5f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Projectile.velocity.X > -0.01f && Projectile.velocity.X < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
            if (Main.rand.NextBool(4))
            {
                int fireIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[fireIndex];
                dust.position.X -= 2f;
                dust.position.Y += 2f;
                dust.scale += Main.rand.Next(50) * 0.01f;
                dust.noGravity = true;
                dust.velocity.Y -= 2f;
            }
            if (Main.rand.NextBool(10))
            {
                int fireIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[fireIndex];
                dust.position.X -= 2f;
                dust.position.Y += 2f;
                dust.scale += 0.3f + Main.rand.Next(50) * 0.01f;
                dust.noGravity = true;
                dust.velocity *= 0.1f;
            }
        }
        /// <summary>撞到物块时不销毁，并把朝向计时设为十帧。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[1] = 10f;
            return false;
        }
        /// <summary>命中 NPC 时施加一百二十帧着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }
        /// <summary>PvP 命中同样施加一百二十帧着火。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }
        /// <summary>
        /// 按全部历史位置从百分之百到约百分之五逐层线性衰减透明度并绘制残影；
        /// 历史位置第一项与当前弹幕重合，因此不再重复绘制本体。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            Rectangle frame = new(0, frameHeight * Projectile.frame, texture.Width, frameHeight);
            Vector2 origin = frame.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 centerOffset = Projectile.Size / 2f;
            for (int index = 0; index < Projectile.oldPos.Length; index++)
            {
                Vector2 drawPosition = Projectile.oldPos[index] + centerOffset
                    - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor)
                    * ((float)(Projectile.oldPos.Length - index) / Projectile.oldPos.Length);
                Main.spriteBatch.Draw(texture, drawPosition, frame, color
                    , Projectile.rotation, origin, Projectile.scale, effects, 0f);
            }
            return false;
        }
    }
}
