using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法帽随机释放的亮绿色无限穿透魔法斧。</summary>
    internal sealed class MagicAxe : ModProjectile
    {
        /// <summary>记录冲刺结束后的停顿计数和下一次冲刺等待。</summary>
        private int counter;
        /// <summary>注册四帧历史轨迹和召唤攻击标签。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置无限穿透、八帧本地免疫、三秒寿命与一次额外更新。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 52;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.alpha = 255;
        }
        /// <summary>执行出生等待、防堆叠、返航追击、短停顿与十六速度冲刺。</summary>
        public override void AI()
        {
            Projectile.rotation += 0.075f;
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 50);
            ProjUtil.MinionAntiClump(Projectile);
            if (Projectile.ai[1] <= 30f)
            {
                Projectile.ai[1] += 1f;
                return;
            }
            bool charging = false;
            if (Projectile.ai[0] == 2f)
            {
                counter++;
                Projectile.extraUpdates = 4;
                if (counter > 30)
                {
                    counter = 1;
                    Projectile.ai[0] = 0f;
                    Projectile.extraUpdates = 1;
                    Projectile.numUpdates = 0;
                    Projectile.netUpdate = true;
                }
                else
                {
                    charging = true;
                }
            }
            if (charging)
                return;
            Vector2 target = Projectile.position;
            float homingRange = MagicHat.Range;
            bool foundTarget = false;
            Player player = Main.player[Projectile.owner];
            if (player.HasMinionAttackTargetNPC)
            {
                NPC npc = Main.npc[player.MinionAttackTargetNPC];
                if (npc.CanBeChasedBy(Projectile))
                {
                    float distance = Vector2.Distance(npc.Center, Projectile.Center);
                    if (distance < homingRange)
                    {
                        homingRange = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            else
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.CanBeChasedBy(Projectile))
                        continue;
                    float distance = Vector2.Distance(npc.Center, Projectile.Center);
                    if (!foundTarget && distance < homingRange)
                    {
                        homingRange = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            float forcedReturnDistance = foundTarget ? 2500f : 1200f;
            if (Vector2.Distance(player.Center, Projectile.Center) > forcedReturnDistance)
            {
                Projectile.ai[0] = 1f;
                Projectile.netUpdate = true;
            }
            if (foundTarget && Projectile.ai[0] == 0f)
            {
                Vector2 toTarget = target - Projectile.Center;
                float targetDistance = toTarget.Length();
                toTarget = toTarget.SafeNormalize(Vector2.UnitY);
                float speed = targetDistance > 200f ? 24f : -12f;
                Projectile.velocity = (Projectile.velocity * 40f + toTarget * speed) / 41f;
            }
            else
            {
                bool returning = Projectile.ai[0] == 1f;
                float speed = returning ? 15f : 6f;
                Vector2 toPlayer = player.Center - Projectile.Center + new Vector2(0f, -60f);
                float playerDistance = toPlayer.Length();
                if (playerDistance > 200f && speed < 8f)
                    speed = 8f;
                if (playerDistance < 400f && returning
                    && !Collision.SolidCollision(Projectile.position, Projectile.width
                        , Projectile.height))
                {
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                if (playerDistance > 2000f)
                {
                    Projectile.Center = player.Center;
                    Projectile.netUpdate = true;
                }
                if (playerDistance > 70f)
                {
                    Projectile.velocity = (Projectile.velocity * 40f
                        + toPlayer.SafeNormalize(Vector2.UnitY) * speed) / 41f;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    Projectile.velocity = new Vector2(-0.15f, -0.05f);
                }
            }
            if (counter > 0)
                counter += Main.rand.Next(1, 4);
            if (counter > 30)
            {
                counter = 0;
                Projectile.netUpdate = true;
            }
            if (Projectile.ai[0] == 0f && counter == 0 && foundTarget
                && homingRange < 500f && Main.myPlayer == Projectile.owner)
            {
                counter += 1;
                Projectile.ai[0] = 2f;
                Projectile.velocity = (target - Projectile.Center)
                    .SafeNormalize(Vector2.UnitY) * 16f;
                Projectile.netUpdate = true;
            }
        }
        /// <summary>以亮绿色发光通道绘制斧刃。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(0, 255, 111, Projectile.alpha);
        /// <summary>绘制四帧历史旋转残影和当前斧体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile
                , ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
        /// <summary>命中 NPC 时尝试施加灾厄、冰河、瘟疫与圣火各一百二十帧。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ApplyHitDebuffs(target);
        }
        /// <summary>PvP 命中使用相同的四类灾厄减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            ApplyPlayerDebuffs(target);
        }
        /// <summary>按当前灾厄分支给 NPC 施加四类减益。</summary>
        private static void ApplyHitDebuffs(NPC target)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", 120);
        }
        /// <summary>按当前灾厄分支给 PvP 玩家施加四类减益。</summary>
        private static void ApplyPlayerDebuffs(Player target)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 120);
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", 120);
        }
        /// <summary>消失时释放十枚虹彩魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.RainbowTorch
                    , velocity.X, velocity.Y, 160
                    , new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), 0.75f);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}
