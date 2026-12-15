using System;
using System.IO;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 硫海核爆：两列七行共十四帧，每六次更新推进一格；普通形态播放完即销毁，
    /// 潜行形态随后转为持续九十九帧、每帧结算伤害并不断喷发酸尘的辐射区。
    /// </summary>
    internal sealed class SulphuricNukesplosion : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前核爆是否由潜行攻击生成，决定动画结束后的持续伤害阶段。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>当前动画列，范围零至一。</summary>
        private int frameX;
        /// <summary>当前动画行，范围零至六。</summary>
        private int frameY;
        /// <summary>是否已经进入潜行核爆的持续伤害阶段。</summary>
        private bool stealthyNuke;
        /// <summary>负一表示仍在播放动画，零表示等待启动持续区，正一表示持续区已启动。</summary>
        private int boomerTime = -1;
        /// <summary>每帧喷发的硫海酸尘数量，动画后半段持续增长，临近结束逐步衰减。</summary>
        private int dustLoop = 30;
        /// <summary>把潜行状态写入额外 AI 数据，确保各端同时进入持续辐射阶段。</summary>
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
        /// 使用一百四十乘二百九十判定、无限穿透、三百帧寿命，并启用同类静态受击冷却十一帧。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 140;
            Projectile.height = 290;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 11;
        }
        /// <summary>
        /// 潜行持续阶段启动时把寿命重置为九十九帧、把静态受击冷却降为九帧并每帧结算伤害；
        /// 最后十五帧逐步减少尘量。动画后半段每帧追加一或二点尘量，并按极坐标喷射带颜色的酸尘。
        /// </summary>
        public override bool PreAI()
        {
            if (stealthyNuke && boomerTime > -1)
            {
                if (boomerTime == 0)
                {
                    Projectile.timeLeft = 99;
                    Projectile.position = Projectile.Center;
                    Projectile.position.X -= Projectile.width / 2f;
                    Projectile.position.Y -= Projectile.height / 2f;
                    Projectile.idStaticNPCHitCooldown = 9;
                    boomerTime = 1;
                }
                if (Projectile.timeLeft <= 15)
                    dustLoop--;
                Projectile.Damage();
            }
            if (!stealthyNuke || frameX < 1)
                return true;
            if (boomerTime == -1)
                dustLoop += Main.rand.Next(1, 3);
            int dustType = GetAcidDustType();
            for (int index = 0; index < dustLoop; index++)
            {
                float scale = Main.rand.NextFloat(0.5f, 1.5f);
                float randomX = Main.rand.NextFloat(-30f, 30f);
                float randomY = Main.rand.NextFloat(-30f, 30f);
                float randomVelocity = Main.rand.NextFloat(5f, 24f);
                float speed = (float)Math.Sqrt(randomX * randomX + randomY * randomY);
                speed = randomVelocity / speed;
                randomX *= speed;
                randomY *= speed;
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType);
                Dust dust = Main.dust[dustIndex];
                dust.position.X = Projectile.Center.X + Main.rand.NextFloat(-10f, 10f);
                dust.position.Y = Projectile.Center.Y + Main.rand.NextFloat(-10f, 10f);
                dust.velocity.X = randomX;
                dust.velocity.Y = randomY;
                dust.scale = scale;
                dust.noGravity = true;
                dust.color = new Color(49, 180, 142);
            }
            return true;
        }
        /// <summary>
        /// 动画期间连续播放两列七行的十四帧，每六帧推进一格并累计帧计数器；
        /// 播放完后普通核爆销毁，潜行核爆进入持续区并隐藏动画弹幕。
        /// 首帧把纵坐标上移半个高度，使爆炸中心对齐地面落点。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (boomerTime != -1)
                return;
            if (StealthStrike)
                stealthyNuke = true;
            Projectile.frameCounter += 1;
            if (Projectile.frameCounter % 6 == 0)
            {
                frameY += 1;
                if (frameY >= 7)
                {
                    frameX += 1;
                    frameY = 0;
                }
                if (frameX >= 2)
                {
                    if (!stealthyNuke)
                    {
                        Projectile.Kill();
                    }
                    else
                    {
                        boomerTime = 0;
                        Projectile.hide = true;
                    }
                }
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.position.Y -= Projectile.height / 2;
                Projectile.localAI[0] = 1f;
            }
        }
        /// <summary>核爆命中 NPC 时施加六百帧辐射，潜行形态延长至一千二百帧。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int duration = 10 * (stealthyNuke ? 120 : 60);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Irradiated", duration);
        }
        /// <summary>PvP 命中使用与 NPC 相同的六百或一千二百帧辐射时长。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            int duration = 10 * (stealthyNuke ? 120 : 60);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Irradiated", duration);
        }
        /// <summary>
        /// 从两列七行的图集按当前行列裁剪一百四十乘二百九十单帧，
        /// 以固定白色和原尺寸在弹幕中心绘制。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Rectangle frame = new(frameX * Projectile.width, frameY * Projectile.height
                , Projectile.width, Projectile.height);
            Texture2D texture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Projectiles/Rogue/SulphuricNukesplosion").Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, frame
                , Color.White, Projectile.rotation, Projectile.Size / 2f, 1f
                , SpriteEffects.None, 0f);
            return false;
        }
        /// <summary>
        /// 以中心到目标矩形四角的最短距离判断两百像素圆形范围；
        /// 动画阶段仍先执行一次矩形相交判断，再使用同一角点距离作为最终命中结果。
        /// </summary>
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (boomerTime == -1)
                projHitbox.Intersects(targetHitbox);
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
            return minimumDistance <= 200f;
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
