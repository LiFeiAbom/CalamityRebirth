using System;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 毁灭弹：十二像素判定、一次穿透、双倍更新频率与三百帧寿命；
    /// 前十六轮更新逐渐显形，显形到一半后锁定三百像素内首个有视线的目标并按三十权重转向，
    /// 命中或接近目标时爆炸成五十像素范围伤害。
    /// </summary>
    internal sealed class DestructionBolt : ModProjectile
    {
        /// <summary>暗色烟雾与追踪射流共用尘类型。</summary>
        private const int TrailDust = DustID.SpookyWood;
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>注册十格历史位置缓存与一号拖尾模式。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 1;
        }
        /// <summary>
        /// 使用十二像素判定、一次穿透、双倍更新频率、三百帧寿命；
        /// 初始全透明、关闭物块碰撞并使用盗贼伤害类型。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；每八次更新有八分之一概率生成一粒跟随速度一半的尘，
        /// 每帧减少八点透明度并按速度角旋转。首 AI 参数零时初始化负随机相位；
        /// 参数一且所属客户端显形过半后寻找首个三百像素内有视线的 NPC，四像素内直接自毁，
        /// 否则锁定目标进入追踪；锁定时目标失效会重置搜索，目标过近会自毁，
        /// 否则以三十权重把速度每帧插值向目标方向六点速度。参数一到五循环推进，
        /// 本地相位每四十八更新归零。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Main.rand.Next(8) == 0)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width
                    , Projectile.height, TrailDust, Projectile.velocity.X * 0.5f
                    , Projectile.velocity.Y * 0.5f);
            }
            if (Projectile.alpha > 0)
                Projectile.alpha -= 8;
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y
                , Projectile.velocity.X) + 1.57f;
            const float searchCycle = 5f;
            const float searchRange = 300f;
            const float homingSpeed = 6f;
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                Projectile.localAI[0] = -Main.rand.Next(48);
            }
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                if (Projectile.alpha < 128)
                {
                    int targetIndex = -1;
                    float minimumDistance = searchRange;
                    for (int index = 0; index < Main.maxNPCs; index++)
                    {
                        NPC npc = Main.npc[index];
                        if (!npc.active || !npc.CanBeChasedBy(Projectile, false))
                            continue;
                        Vector2 targetCenter = npc.Center;
                        float distance = Vector2.Distance(targetCenter, Projectile.Center);
                        if (distance >= minimumDistance || targetIndex != -1
                            || !Collision.CanHitLine(Projectile.Center, 1, 1
                                , targetCenter, 1, 1))
                            continue;
                        minimumDistance = distance;
                        targetIndex = index;
                    }
                    if (minimumDistance < 4f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (targetIndex != -1)
                    {
                        Projectile.ai[1] = searchCycle + 1f;
                        Projectile.ai[0] = targetIndex;
                        Projectile.netUpdate = true;
                    }
                }
            }
            else if (Projectile.ai[1] > searchCycle)
            {
                Projectile.ai[1] += 1f;
                int targetIndex = (int)Projectile.ai[0];
                if (!Main.npc[targetIndex].active
                    || !Main.npc[targetIndex].CanBeChasedBy(Projectile, false))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Vector2 targetDirection = Main.npc[targetIndex].Center
                        - Projectile.Center;
                    if (targetDirection.Length() < 10f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (targetDirection != Vector2.Zero)
                    {
                        targetDirection.Normalize();
                        targetDirection *= homingSpeed;
                    }
                    const float inertia = 30f;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1f)
                        + targetDirection) / inertia;
                }
            }
            if (Projectile.ai[1] >= 1f && Projectile.ai[1] < searchCycle)
            {
                Projectile.ai[1] += 1f;
                if (Projectile.ai[1] == searchCycle)
                    Projectile.ai[1] = 1f;
            }
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == 48f)
                Projectile.localAI[0] = 0f;
        }
        /// <summary>按十格历史位置与两步取样绘制一号模式残影和本体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type]
                , lightColor, 2);
            return false;
        }
        /// <summary>透明度低于一百二十八后才允许造成伤害。</summary>
        public override bool? CanDamage() => Projectile.alpha < 128;
        /// <summary>
        /// 消失时把中心保持不变地扩成五十像素命中框，设置无限穿透与十帧本地冷却，
        /// 执行一次范围伤害并播放爆炸音效；随后生成二十粒高扩散烟雾与四十五轮双速暗尘，
        /// 再生成九轮四向爆炸烟雾 Gore。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.position.X -= Projectile.width / 2f;
            Projectile.position.Y -= Projectile.height / 2f;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int index = 0; index < 20; index++)
            {
                int smokeIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 2f);
                Main.dust[smokeIndex].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[smokeIndex].scale = 0.5f;
                    Main.dust[smokeIndex].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int index = 0; index < 45; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, TrailDust, 0f, 0f, 100, default, 3f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 5f;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, TrailDust, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 2f;
            }
            SpawnExplosionGores(9);
        }
        /// <summary>按指定轮数生成四向烟雾 Gore，速度倍率按前中后三段取零点六六、零点三三与一。</summary>
        /// <param name="goreAmount">需要生成的爆炸烟雾轮数。</param>
        private void SpawnExplosionGores(int goreAmount)
        {
            if (Main.netMode == NetmodeID.Server)
                return;
            Vector2 source = Projectile.Center - new Vector2(24f, 24f);
            for (int index = 0; index < goreAmount; index++)
            {
                float velocityMult = 0.33f;
                if (index < goreAmount / 3)
                    velocityMult = 0.66f;
                if (index >= 2 * goreAmount / 3)
                    velocityMult = 1f;
                SpawnGoreBurst(source, velocityMult);
            }
        }
        /// <summary>创建四枚烟雾 Gore，并对首枚引用按旧式流程连续施加四向速度缩放与偏移。</summary>
        /// <param name="source">烟雾 Gore 的生成位置。</param>
        /// <param name="velocityMult">传给旧式爆炸烟雾算法的速度倍率。</param>
        private void SpawnGoreBurst(Vector2 source, float velocityMult)
        {
            int smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            Gore gore = Main.gore[smoke];
            gore.velocity *= velocityMult;
            gore.velocity.X += 1f;
            gore.velocity.Y += 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X -= 1f;
            gore.velocity.Y += 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X += 1f;
            gore.velocity.Y -= 1f;
            smoke = Gore.NewGore(Projectile.GetSource_FromThis(), source, default
                , Main.rand.Next(61, 64), 1f);
            gore.velocity *= velocityMult;
            gore.velocity.X -= 1f;
            gore.velocity.Y -= 1f;
        }
    }
}
